namespace AdventOfCode.Framework;

internal enum InputKind
{
    Real,
    Example,
}

internal static class PuzzleInput
{
    public static string PathFor(int year, int day, InputKind kind)
    {
        string suffix = kind == InputKind.Example ? ".example" : "";
        return Path.Combine(AocPaths.Root, "inputs", year.ToString(CultureInfo.InvariantCulture), $"day{day:00}{suffix}.txt");
    }

    public static string PathFor(Puzzle puzzle, InputKind kind) => PathFor(puzzle.Year, puzzle.Day, kind);

    public static bool IsReady(Puzzle puzzle, InputKind kind)
    {
        FileInfo file = new(PathFor(puzzle, kind));
        return file.Exists && file.Length > 0;
    }

    public static string Read(Puzzle puzzle, InputKind kind)
        => File.ReadAllText(PathFor(puzzle, kind)).ReplaceLineEndings("\n").TrimEnd('\n');

    public static string Describe(InputKind kind) => kind == InputKind.Example ? "example input" : "real input";
}
