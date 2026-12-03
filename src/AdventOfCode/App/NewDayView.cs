using AdventOfCode.Framework;

namespace AdventOfCode.App;

internal static class NewDayView
{
    public static int Show(int year, int day)
    {
        if (!Scaffold.IsValidDate(year, day))
        {
            AnsiConsole.MarkupLine("[red]Years start at 2015 and days go from 1 to 25.[/]");
            return 1;
        }

        IReadOnlyList<string> created = Scaffold.NewDay(year, day);
        if (created.Count == 0)
        {
            AnsiConsole.MarkupLine($"[yellow]Day {day:00} of {year} already exists.[/]");
            return 0;
        }

        foreach (string path in created)
        {
            AnsiConsole.MarkupLine($"[green]Created[/] {Markup.Escape(path)}");
        }

        AnsiConsole.MarkupLine("[dim]The day appears in the menu at the next start, once dotnet run has built it.[/]");
        AnsiConsole.MarkupLine($"[dim]Its puzzle:[/] [link]{Site.PuzzleUrl(year, day)}[/]");
        return 0;
    }

    public static int NextDay(int year)
    {
        int day = 1;
        while (day < 25 && File.Exists(Scaffold.ClassPathFor(year, day)))
        {
            day++;
        }

        return day;
    }
}
