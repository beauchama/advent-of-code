using AdventOfCode.Framework;

namespace AdventOfCode.Y2026;

[Puzzle(2026, 3)]
internal static class Day03
{
    private const char Tree = '#';

    [Part(1)]
    public static long CountSquare(string input)
    {
        int square = 0;

        ReadOnlySpan<string> lines = input.Split('\n');

        int height = lines.Length;
        int width = lines[0].Length;

        for (int y = 0; y < height; y++)
        {
            if (!lines[y].Contains(Tree))
                continue;

            for (int x = 0; x < width; x++)
            {
                if (lines[y][x] != Tree)
                {
                    continue;
                }

                int right = lines[y].IndexOf(Tree, x + 1);

                while (right != -1)
                {
                    int size = right - x;

                    if (y + size >= height)
                        break;

                    if (lines[y + size][x] == Tree && lines[y + size][right] == Tree)
                        square++;

                    right = lines[y].IndexOf(Tree, right + 1);
                }
            }
        }

        return square;
    }

    [Part(1)]
    public static long OptimizedCountSquare(ReadOnlySpan<char> map)
    {
        int square = 0;

        int width = map.IndexOf('\n');
        int stride = width + 1;
        int height = (map.Length + 1) / stride;

        for (int y = 0; y < height; y++)
        {
            ReadOnlySpan<char> line = map.Slice(y * stride, width);

            for (int x = 0; x < width; x++)
            {
                if (line[x] != Tree)
                    continue;

                int right = NextTree(line, x + 1);

                while (right != -1)
                {
                    int size = right - x;

                    if (y + size >= height)
                        break;

                    if (At(map, stride, x, y + size) == Tree && At(map, stride, right, y + size) == Tree)
                        square++;

                    right = NextTree(line, right + 1);
                }
            }
        }

        return square;

        static int NextTree(ReadOnlySpan<char> line, int start)
        {
            int offset = line[start..].IndexOf(Tree);

            return offset == -1 ? -1 : start + offset;
        }
    }

    [Part(1)]
    public static long OptimizedCountSquare2(ReadOnlySpan<char> map)
    {
        int square = 0;

        int width = map.IndexOf('\n');
        int stride = width + 1;
        int height = (map.Length + 1) / stride;

        Span<int> trees = stackalloc int[width];

        for (int y = 0; y < height; y++)
        {
            int count = 0;
            ReadOnlySpan<char> line = map.Slice(y * stride, width);

            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == Tree)
                    trees[count++] = i;
            }

            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    int size = trees[j] - trees[i];

                    if (y + size >= height)
                        break;

                    if (At(map, stride, trees[i], y + size) == Tree && At(map, stride, trees[j], y + size) == Tree)
                        square++;
                }
            }
        }

        return square;
    }

    [Part(1)]
    public static long OptimizedCountSquareWithoutIf(ReadOnlySpan<char> map)
    {
        int square = 0;

        int width = map.IndexOf('\n');
        int stride = width + 1;
        int height = (map.Length + 1) / stride;

        Span<int> trees = stackalloc int[width];

        for (int y = 0; y < height; y++)
        {
            int count = 0;
            ReadOnlySpan<char> line = map.Slice(y * stride, width);

            for (int i = 0; i < line.Length; i++)
            {
                trees[count] = i;
                count += line[i] == Tree ? 1 : 0;
            }

            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    int size = trees[j] - trees[i];

                    if (y + size >= height)
                        break;

                    if (At(map, stride, trees[i], y + size) == Tree && At(map, stride, trees[j], y + size) == Tree)
                        square++;
                }
            }
        }

        return square;
    }

    [Part(1)]
    public static long OptimizedCountSquareLessSearch(ReadOnlySpan<char> map)
    {
        int square = 0;

        int width = map.IndexOf('\n');
        int stride = width + 1;
        int height = (map.Length + 1) / stride;

        Span<int> trees = stackalloc int[width];

        for (int y = 0; y < height; y++)
        {
            int count = 0;
            ReadOnlySpan<char> line = map.Slice(y * stride, width);

            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == Tree)
                    trees[count++] = i;
            }

            for (int i = 0; i < count; i++)
            {
                int left = trees[i];

                for (int j = i + 1; j < count; j++)
                {
                    int right = trees[j];
                    int size = right - left;

                    if (y + size >= height)
                        break;

                    int bottom = (y + size) * stride;

                    if (map[bottom + left] == Tree && map[bottom + right] == Tree)
                        square++;
                }
            }
        }

        return square;
    }

    [Part(2)]
    public static long Part2(string input) => throw new NotImplementedException();

    private static char At(ReadOnlySpan<char> map, int stride, int x, int y) => map[(y * stride) + x];
}
