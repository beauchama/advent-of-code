using AdventOfCode.Framework;

namespace AdventOfCode.Y2026;

[Puzzle(2026, 2)]
internal static class Day02
{
    private const string _colors = "roygbv";

    [Part(1)]
    public static long Distance(ReadOnlySpan<char> input)
    {
        int current = 0;
        long distance = 0;

        ReadOnlySpan<char> colors = _colors.AsSpan();

        foreach (char c in input)
        {
            int target = colors.IndexOf(c);
            int step = (((target - current) % 6) + 6) % 6;

            distance += step == 0 ? 6 : step;
            current = target;
        }

        return distance;
    }

    [Part(1)]
    public static long OptimizedDistance(ReadOnlySpan<char> input)
    {
        int current = 0;
        long wraps = 0;

        foreach (char c in input)
        {
            int target = c switch
            {
                'r' => 0,
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                _ => 5,
            };

            if (target <= current)
                wraps++;

            current = target;
        }

        return current + (6 * wraps);
    }

    [Part(2)]
    public static long OrderedDistance(string input)
        => Distance([.. input.OrderBy(static c => "rvbgyo".AsSpan().IndexOf(c))]);

    [Part(2)]
    public static long OptimizedOrderedDistance(string input)
    {
        ReadOnlySpan<char> order = "rvbgyo";

        int last = order.Length - 1;

        while (last > 0 && !input.Contains(order[last]))
            last--;

        return (6L * input.Length) - last;
    }
}
