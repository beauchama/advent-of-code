using System.Diagnostics;

namespace AdventOfCode.Framework;

internal static class Site
{
    public static string CalendarUrl(int year) => $"https://adventofcode.com/{year}";

    public static string PuzzleUrl(int year, int day) => $"https://adventofcode.com/{year}/day/{day}";

    public static string InputUrl(int year, int day) => $"{PuzzleUrl(year, day)}/input";

    public static void Open(string url)
    {
        AnsiConsole.MarkupLine($"Opening [link]{url}[/]");
        using Process? _ = Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }
}
