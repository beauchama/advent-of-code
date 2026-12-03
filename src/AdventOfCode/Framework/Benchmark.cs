using System.Diagnostics;

namespace AdventOfCode.Framework;

internal readonly record struct Attempt(string Answer, TimeSpan Time, long Allocated);

internal readonly record struct Measurement(
    string Answer,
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
        long warmupStart = Stopwatch.GetTimestamp();
        TAnswer? answer = solve(input);
        int warmupCalls = 1;
        while (Stopwatch.GetElapsedTime(warmupStart) < WarmupTime)
        {
            answer = solve(input);
            warmupCalls++;
        }

        double secondsPerCall = Stopwatch.GetElapsedTime(warmupStart).TotalSeconds / warmupCalls;
        int batch = (int)Math.Clamp(Math.Ceiling(BatchTime.TotalSeconds / secondsPerCall), 1, int.MaxValue);
        long[] samples = new long[(int)Math.Clamp(MeasureTime.TotalSeconds / (secondsPerCall * batch), 1, MaxSamples)];

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
        for (int i = 0; i < samples.Length; i++)
        {
            long start = Stopwatch.GetTimestamp();
            for (int call = 0; call < batch; call++)
            {
                answer = solve(input);
            }

            samples[i] = Stopwatch.GetTimestamp() - start;
        }

        long allocated = GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore;
        long calls = (long)samples.Length * batch;

        Array.Sort(samples);
        return new Measurement(
            Format(answer),
            calls,
            Nanoseconds(samples[samples.Length / 2], batch),
            Nanoseconds(samples[0], batch),
            (double)allocated / calls);
    }

    private static double Nanoseconds(long ticks, int batch) => ticks * 1e9 / Stopwatch.Frequency / batch;

    private static string Format<TAnswer>(TAnswer answer) => answer?.ToString() ?? "null";
}
