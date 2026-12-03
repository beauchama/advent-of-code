using AdventOfCode.Framework;

namespace AdventOfCode.App;

internal static class Menu
{
    public static int Show()
    {
        while (true)
        {
            AnsiConsole.Write(new Rule("[bold yellow]Advent of Code[/]"));
            Choice choice = AnsiConsole.Prompt(
                new SelectionPrompt<Choice>()
                    .Title("What now?")
                    .UseConverter(Describe)
                    .AddChoices(Choice.Run, Choice.Bench, Choice.History, Choice.NewDay, Choice.NewYear, Choice.Open, Choice.Quit));

            switch (choice)
            {
                case Choice.Run:
                    WithPuzzle(RunView.Show);
                    break;
                case Choice.Bench:
                    WithPuzzle(BenchView.Show);
                    break;
                case Choice.History:
                    WithPuzzle(HistoryView.Show);
                    break;
                case Choice.NewDay:
                    NewDay();
                    break;
                case Choice.NewYear:
                    NewYear();
                    break;
                case Choice.Open:
                    Open();
                    break;
                case Choice.Quit:
                    return 0;
            }

            AnsiConsole.WriteLine();
        }
    }

    private static string Describe(Choice choice) => choice switch
    {
        Choice.Run => "Run a day",
        Choice.Bench => "Benchmark a day",
        Choice.History => "Show the history of a day",
        Choice.NewDay => "Create a day",
        Choice.NewYear => "Create a year",
        Choice.Open => "Open adventofcode.com",
        _ => "Quit",
    };

    private static void WithPuzzle(Func<Puzzle, InputKind, int> action)
    {
        if (PuzzleRegistry.All.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No puzzle yet: create a day first.[/]");
            return;
        }

        int year = ChooseYear();
        Puzzle puzzle = AnsiConsole.Prompt(
            new SelectionPrompt<Puzzle>()
                .Title($"Which [yellow]day[/] of {year}?")
                .PageSize(13)
                .UseConverter(puzzle => PuzzleInput.IsReady(puzzle, InputKind.Real)
                    ? $"Day {puzzle.Day:00}"
                    : $"Day {puzzle.Day:00} [dim](no input)[/]")
                .AddChoices(PuzzleRegistry.All.Where(puzzle => puzzle.Year == year)));

        InputKind kind = PuzzleInput.IsReady(puzzle, InputKind.Example)
            ? AnsiConsole.Prompt(
                new SelectionPrompt<InputKind>()
                    .Title("Which [yellow]input[/]?")
                    .UseConverter(PuzzleInput.Describe)
                    .AddChoices(InputKind.Real, InputKind.Example))
            : InputKind.Real;

        action(puzzle, kind);
    }

    private static void NewDay()
    {
        int year = ChooseYear();
        int day = AnsiConsole.Prompt(
            new TextPrompt<int>($"Which [yellow]day[/] of {year}?")
                .DefaultValue(NewDayView.NextDay(year))
                .Validate(day => day is >= 1 and <= 25, "[red]Days go from 1 to 25.[/]"));

        NewDayView.Show(year, day);
        if (AnsiConsole.Confirm("Open its puzzle and its input in the browser?"))
        {
            Site.Open(Site.PuzzleUrl(year, day));
            Site.Open(Site.InputUrl(year, day));
        }
    }

    private static void NewYear()
    {
        int next = PuzzleRegistry.All.Count > 0 ? Puzzle.LatestYear + 1 : DateTime.Today.Year;
        int year = AnsiConsole.Prompt(
            new TextPrompt<int>("Which [yellow]year[/]?")
                .DefaultValue(next)
                .Validate(year => year >= 2015, "[red]Advent of Code started in 2015.[/]"));

        NewDayView.Show(year, 1);
    }

    private static void Open()
    {
        int year = ChooseYear();

        int days = year >= 2025 ? 12 : 25;
        int day = AnsiConsole.Prompt(
            new SelectionPrompt<int>()
                .Title("Which [yellow]page[/]?")
                .PageSize(14)
                .UseConverter(day => day == 0 ? $"Calendar of {year}" : $"Day {day:00}")
                .AddChoices(Enumerable.Range(0, days + 1)));

        if (day == 0)
        {
            Site.Open(Site.CalendarUrl(year));
            return;
        }

        Page page = AnsiConsole.Prompt(
            new SelectionPrompt<Page>()
                .Title("The puzzle or its input?")
                .AddChoices(Page.Puzzle, Page.Input));
        Site.Open(page == Page.Puzzle ? Site.PuzzleUrl(year, day) : Site.InputUrl(year, day));
    }

    private static int ChooseYear()
    {
        int[] years = [.. PuzzleRegistry.All.Select(puzzle => puzzle.Year).Distinct().OrderDescending()];
        return years.Length switch
        {
            0 => DateTime.Today.Year,
            1 => years[0],
            _ => AnsiConsole.Prompt(new SelectionPrompt<int>().Title("Which [yellow]year[/]?").AddChoices(years)),
        };
    }

    private enum Choice
    {
        Run,
        Bench,
        History,
        NewDay,
        NewYear,
        Open,
        Quit,
    }

    private enum Page
    {
        Puzzle,
        Input,
    }
}
