namespace AdventOfCode.Framework;

internal static class Scaffold
{
    public static bool IsValidDate(int year, int day) => year >= 2015 && day is >= 1 and <= 25;

    public static string ClassPathFor(int year, int day)
        => Path.Combine(AocPaths.Project, year.ToString(CultureInfo.InvariantCulture), $"Day{day:00}.cs");

    public static IReadOnlyList<string> NewDay(int year, int day)
    {
        List<string> created = [];

        string classPath = ClassPathFor(year, day);
        if (!File.Exists(classPath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(classPath)!);
            File.WriteAllText(classPath, Template(year, day));
            created.Add(classPath);
        }

        foreach (InputKind kind in (ReadOnlySpan<InputKind>)[InputKind.Real, InputKind.Example])
        {
            string inputPath = PuzzleInput.PathFor(year, day, kind);
            if (!File.Exists(inputPath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(inputPath)!);
                File.WriteAllText(inputPath, "");
                created.Add(inputPath);
            }
        }

        return created;
    }

    private static string Template(int year, int day)
    {
        return $$"""
            using AdventOfCode.Framework;

            namespace AdventOfCode.Y{{year}};

            [Puzzle({{year}}, {{day}})]
            internal static class Day{{day:00}}
            {
                [Part(1)]
                public static long Part1(string input) => throw new NotImplementedException();

                [Part(2)]
                public static long Part2(string input) => throw new NotImplementedException();
            }

            """.ReplaceLineEndings();
    }
}
