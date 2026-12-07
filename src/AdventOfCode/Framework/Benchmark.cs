using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace AdventOfCode.Framework;

internal readonly record struct Attempt(string Answer, TimeSpan Time, long Allocated);

internal readonly record struct Measurement(
    string Answer,
    int Samples,
    long Calls,
    double MedianNanoseconds,
    double MinNanoseconds,
    double AllocatedPerCall);

internal static class Benchmark
{
    private const int MaxSamples = 10_000;

    private static readonly TimeSpan WarmupTime = TimeSpan.FromMilliseconds(300);
    private static readonly TimeSpan MeasureTime = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan BatchTime = TimeSpan.FromMicroseconds(10);

    public static Attempt Once<TAnswer>(Func<string, TAnswer> solve, string input)
    {
        long allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
        long start = Stopwatch.GetTimestamp();
        TAnswer? answer = solve(input);
        TimeSpan time = Stopwatch.GetElapsedTime(start);
        long allocated = GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore;

        return new Attempt(Format(answer), time, allocated);
    }

    public static Measurement Measure<TAnswer>(Func<string, TAnswer> solve, string input)
    {
        // Reading the clock takes longer than a fast call: the batches grow until one lasts BatchTime.
        int batch = 1;
        TimeSpan fastest = TimeSpan.MaxValue;
        TAnswer answer;
        long warmupStart = Stopwatch.GetTimestamp();
        do
        {
            TimeSpan time = Stopwatch.GetElapsedTime(0, TimeBatch(solve, input, batch, out answer));
            if (time < BatchTime)
            {
                batch *= 2;
                fastest = TimeSpan.MaxValue;
            }
            else if (time < fastest)
            {
                fastest = time;
            }
        }
        while (fastest == TimeSpan.MaxValue || Stopwatch.GetElapsedTime(warmupStart) < WarmupTime);

        // The fastest batch, not the average: the first calls run before the JIT has optimized the attempt.
        long[] samples = new long[(int)Math.Clamp(MeasureTime / fastest, 1, MaxSamples)];

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
        for (int i = 0; i < samples.Length; i++)
        {
            samples[i] = TimeBatch(solve, input, batch, out answer);
        }

        long allocated = GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore;
        long calls = (long)samples.Length * batch;

        Array.Sort(samples);
        return new Measurement(
            Format(answer),
            samples.Length,
            calls,
            Nanoseconds(samples[samples.Length / 2], batch),
            Nanoseconds(samples[0], batch),
            (double)allocated / calls);
    }

    // AggressiveOptimization turns tiering off here: the loop stays the same for every attempt, instead of being tuned to the first.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static long TimeBatch<TAnswer>(Func<string, TAnswer> solve, string input, int batch, out TAnswer answer)
    {
        long start = Stopwatch.GetTimestamp();
        TAnswer last = solve(input);
        for (int call = 1; call < batch; call++)
        {
            last = solve(input);
        }

        long ticks = Stopwatch.GetTimestamp() - start;
        answer = last;
        return ticks;
    }

    private static double Nanoseconds(long ticks, int batch) => ticks * 1e9 / Stopwatch.Frequency / batch;

    private static string Format<TAnswer>(TAnswer answer) => answer?.ToString() ?? "null";
}
