using AdventOfCode.Framework;
using System.CommandLine;

namespace AdventOfCode.App;

internal static class Commands
{
    public static RootCommand Create()
    {
        RootCommand root =
        [
            with("Advent of Code: run, benchmark and compare your solutions. Without a command, opens the menu."),
            PuzzleCommand("run", "Run every attempt of a day once and check they agree.", RunView.Show),
            PuzzleCommand("bench", "Benchmark every attempt of a day and compare it with its last benchmark.", BenchView.Show),
            PuzzleCommand("history", "Show the past benchmarks of a day.", HistoryView.Show),
            NewCommand(),
            OpenCommand(),
        ];

        root.SetAction(_ => Menu.Show());
        return root;
    }

    private static Command PuzzleCommand(string name, string description, Func<Puzzle, InputKind, int> action)
    {
        Argument<int> day = new("day") { Description = "The day, from 1 to 25." };
        Option<int?> year = YearOption();
        Option<bool> example = new("--example", "-e") { Description = "Use inputs/<year>/dayNN.example.txt." };

        Command command = new(name, description) { day, year, example };
        command.SetAction(result =>
        {
            Puzzle? puzzle = Find(result.GetValue(year), result.GetValue(day));
            return puzzle is null ? 1 : action(puzzle, result.GetValue(example) ? InputKind.Example : InputKind.Real);
        });

        return command;
    }

    private static Command NewCommand()
    {
        Argument<int?> day = new("day")
        {
            Description = "The day; the one after the last day of the year by default.",
            Arity = ArgumentArity.ZeroOrOne,
        };
        Option<int?> year = YearOption();
        Command newDay = new("day", "Create the class of a day and its empty input files.") { day, year };
        newDay.SetAction(result =>
        {
            int chosenYear = result.GetValue(year) ?? Puzzle.LatestYear;
            return NewDayView.Show(chosenYear, result.GetValue(day) ?? NewDayView.NextDay(chosenYear));
        });

        Argument<int> newYearArgument = new("year") { Description = "The year." };
        Command newYear = new("year", "Create the folder of a year with its first day.") { newYearArgument };
        newYear.SetAction(result => NewDayView.Show(result.GetValue(newYearArgument), 1));

        return new Command("new", "Create a day or a year.") { newDay, newYear };
    }

    private static Command OpenCommand()
    {
        Argument<int?> day = new("day")
        {
            Description = "The day; the calendar of the year when left out.",
            Arity = ArgumentArity.ZeroOrOne,
        };
        Option<int?> year = YearOption();
        Option<bool> input = new("--input", "-i") { Description = "Open the input of the day rather than its puzzle." };

        Command command = new("open", "Open adventofcode.com in the browser.") { day, year, input };
        command.SetAction(result =>
        {
            int chosenYear = result.GetValue(year) ?? Puzzle.LatestYear;
            Site.Open(result.GetValue(day) switch
            {
                null => Site.CalendarUrl(chosenYear),
                { } chosenDay when result.GetValue(input) => Site.InputUrl(chosenYear, chosenDay),
                { } chosenDay => Site.PuzzleUrl(chosenYear, chosenDay),
            });
            return 0;
        });

        return command;
    }

    private static Option<int?> YearOption()
        => new("--year", "-y") { Description = "The year; the latest one with a puzzle by default." };

    private static Puzzle? Find(int? year, int day)
    {
        int chosenYear = year ?? Puzzle.LatestYear;
        Puzzle? puzzle = Puzzle.Find(chosenYear, day);
        if (puzzle is null)
        {
            AnsiConsole.MarkupLine($"[red]No puzzle for day {day} of {chosenYear}.[/] Create it: [blue]aoc new day {day} -y {chosenYear}[/]");
        }

        return puzzle;
    }
}
