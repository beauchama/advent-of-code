using AdventOfCode.Framework;

namespace AdventOfCode.App;

internal static class RunView
{
    public static int Show(Puzzle puzzle, InputKind kind)
    {
        Display.Header(puzzle, kind, "run");
        if (!Display.CheckInput(puzzle, kind))
        {
            return 1;
        }

        if (puzzle.Solutions.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No [[Part]] method yet.[/]");
            return 1;
        }

        string input = PuzzleInput.Read(puzzle, kind);
        Table table = new Table()
            .AddColumn("Part")
            .AddColumn("Attempt")
            .AddColumn("Answer")
            .AddColumn(new TableColumn("Time").RightAligned())
            .AddColumn(new TableColumn("Allocated").RightAligned());

        List<(Solution Solution, Exception Error)> failures = [];
        List<int> disagreements = [];
        foreach (IGrouping<int, Solution> part in puzzle.Solutions.GroupBy(solution => solution.Part))
        {
            List<(Solution Solution, Outcome<Attempt> Outcome)> results = [.. part.Select(solution => (Solution: solution, Outcome: Outcome<Attempt>.Try(() => solution.Run(input))))];
            string reference = results.FirstOrDefault(result => result.Outcome.Succeeded).Outcome.Value.Answer;
            if (results.Any(result => result.Outcome.Succeeded && result.Outcome.Value.Answer != reference))
            {
                disagreements.Add(part.Key);
            }

            foreach ((Solution solution, Outcome<Attempt> outcome) in results)
            {
                if (outcome.Succeeded)
                {
                    Attempt attempt = outcome.Value;
                    table.AddRow(
                        $"{part.Key}",
                        solution.Name,
                        Display.Answer(attempt.Answer, attempt.Answer == reference),
                        Display.Time(attempt.Time),
                        Display.Bytes(attempt.Allocated));
                }
                else if (outcome.NotDone)
                {
                    table.AddRow($"{part.Key}", solution.Name, "[yellow]not done yet[/]", "[dim]-[/]", "[dim]-[/]");
                }
                else
                {
                    table.AddRow($"{part.Key}", solution.Name, "[red]failed[/]", "[dim]-[/]", "[dim]-[/]");
                    failures.Add((solution, outcome.Error!));
                }
            }
        }

        table.Caption("[dim]First call, JIT included: bench measures.[/]");
        AnsiConsole.Write(table);

        foreach (int part in disagreements)
        {
            AnsiConsole.MarkupLine($"[red]The attempts at part {part} disagree.[/]");
        }

        foreach ((Solution solution, Exception error) in failures)
        {
            Display.Failure(solution.Part, solution.Name, error);
        }

        return failures.Count == 0 && disagreements.Count == 0 ? 0 : 1;
    }
}
