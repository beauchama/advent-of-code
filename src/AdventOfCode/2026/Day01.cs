using AdventOfCode.Framework;

namespace AdventOfCode.Y2026;

[Puzzle(2026, 1)]
internal static class Day01
{
    [Part(1)]
    public static int TopThree(string input)
    {
        Dictionary<int, int> ids = [];

        foreach (Range range in input.AsSpan().Split('\n'))
        {
            int id = int.Parse(input[range]);
            if (!ids.TryAdd(id, 1))
            {
                ids[id]++;
            }
        }

        int[] topThree = [.. ids.OrderByDescending(i => i.Value).Take(3).Select(i => i.Key)];
        return topThree[0] * topThree[1] * topThree[2];
    }

    [Part(1)]
    public static int OptimizedTopThree(string input)
    {
        Span<int> counts = stackalloc int[1000];
        ReadOnlySpan<char> span = input.AsSpan();

        foreach (Range range in span.Split('\n'))
            counts[int.Parse(span[range])]++;

        int first = 0;
        int second = 0;
        int third = 0;
        int firstCount = 0;
        int secondCount = 0;
        int thirdCount = 0;

        for (int id = 0; id < counts.Length; id++)
        {
            int count = counts[id];
            if (count <= thirdCount)
                continue;

            if (count > firstCount)
            {
                (third, thirdCount) = (second, secondCount);
                (second, secondCount) = (first, firstCount);
                (first, firstCount) = (id, count);
            }
            else if (count > secondCount)
            {
                (third, thirdCount) = (second, secondCount);
                (second, secondCount) = (id, count);
            }
            else
            {
                (third, thirdCount) = (id, count);
            }
        }

        return first * second * third;
    }

    [Part(2)]
    public static int BottomThree(string input)
    {
        Dictionary<int, int> ids = [];

        foreach (Range range in input.AsSpan().Split('\n'))
        {
            int id = int.Parse(input[range]);
            if (!ids.TryAdd(id, 1))
            {
                ids[id]++;
            }
        }

        int[] a = [.. ids.OrderBy(i => i.Value).Take(3).Select(i => i.Key)];
        return a[0] * a[1] * a[2];
    }

    [Part(2)]
    public static int OptimizedBottomThree(string input)
    {
        Span<int> counts = stackalloc int[1000];
        ReadOnlySpan<char> span = input.AsSpan();

        foreach (Range range in span.Split('\n'))
            counts[int.Parse(span[range])]++;

        int first = 0;
        int second = 0;
        int third = 0;
        int firstCount = int.MaxValue;
        int secondCount = int.MaxValue;
        int thirdCount = int.MaxValue;

        for (int id = 0; id < counts.Length; id++)
        {
            int count = counts[id];
            if (count == 0 || count >= thirdCount)
                continue;

            if (count < firstCount)
            {
                (third, thirdCount) = (second, secondCount);
                (second, secondCount) = (first, firstCount);
                (first, firstCount) = (id, count);
            }
            else if (count < secondCount)
            {
                (third, thirdCount) = (second, secondCount);
                (second, secondCount) = (id, count);
            }
            else
            {
                (third, thirdCount) = (id, count);
            }
        }

        return first * second * third;
    }
}
