using AdventOfCode.Framework;

namespace AdventOfCode.App;

internal static class BenchView
{
    public static int Show(Puzzle puzzle, InputKind kind)
    {
        Display.Header(puzzle, kind, "benchmark");
        if (!Display.CheckInput(puzzle, kind))
        {
            return 1;
        }

        if (puzzle.Solutions.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No [[Part]] method yet.[/]");
            return 1;
        }

#if DEBUG
        AnsiConsole.MarkupLine("[yellow]Debug build: the numbers say little. Run with -c Release, as aoc does.[/]");
#endif

        string input = PuzzleInput.Read(puzzle, kind);
        IReadOnlyList<BenchRecord> history = History.Load(puzzle);
        DateTimeOffset date = DateTimeOffset.Now;
        List<BenchRecord> records = [];
        List<(Solution Solution, Exception Error)> failures = [];

        foreach (IGrouping<int, Solution> part in puzzle.Solutions.GroupBy(solution => solution.Part))
        {
            List<(Solution Solution, Outcome<Measurement> Outcome)> results = [];
            foreach (Solution solution in part)
            {
                AnsiConsole.MarkupLine($"[dim]Measuring part {part.Key} · {Markup.Escape(solution.Name)}…[/]");
                results.Add((solution, Outcome<Measurement>.Try(() => solution.Measure(input))));
            }

            List<Measurement> measured = [.. results.Where(result => result.Outcome.Succeeded).Select(result => result.Outcome.Value)];
            string reference = measured.FirstOrDefault().Answer;
            List<Measurement> agreeing = [.. measured.Where(measurement => measurement.Answer == reference)];
            double best = agreeing.Count > 0 ? agreeing.Min(measurement => measurement.MedianNanoseconds) : 0;

            Table table = new Table()
                .Title($"[bold]Part {part.Key}[/]")
                .AddColumn("Attempt")
                .AddColumn("Answer")
                .AddColumn(new TableColumn("Median").RightAligned())
                .AddColumn(new TableColumn("Allocated").RightAligned())
                .AddColumn(new TableColumn("Samples").RightAligned())
                .AddColumn(new TableColumn("Ratio").RightAligned())
                .AddColumn(new TableColumn("Δ time").RightAligned())
                .AddColumn(new TableColumn("Δ alloc").RightAligned());

            foreach ((Solution solution, Outcome<Measurement> outcome) in results)
            {
                if (!outcome.Succeeded)
                {
                    string status = outcome.NotDone ? "[yellow]not done yet[/]" : "[red]failed[/]";
                    table.AddRow(Markup.Escape(solution.Name), status, "", "", "", "", "", "");
                    if (outcome.Error is { } error)
                    {
                        failures.Add((solution, error));
                    }

                    continue;
                }

                Measurement measurement = outcome.Value;
                BenchRecord record = new(
                    date,
                    Environment.MachineName,
                    History.Build,
                    kind,
                    part.Key,
                    solution.Name,
                    measurement.Answer,
                    measurement.Calls,
                    measurement.MedianNanoseconds,
                    measurement.MinNanoseconds,
                    measurement.AllocatedPerCall);
                records.Add(record);

                BenchRecord? previous = history.LastOrDefault(record.Matches);
                double ratio = measurement.MedianNanoseconds / best;
                table.AddRow(
                    Markup.Escape(solution.Name),
                    Display.Answer(measurement.Answer, measurement.Answer == reference),
                    Display.Time(measurement.MedianNanoseconds),
                    Display.Bytes(measurement.AllocatedPerCall),
                    $"{measurement.Samples:N0}",
                    Ratio(ratio, measurement.Answer == reference),
                    previous is null ? "[dim]new[/]" : Display.TimeChange(record.MedianNanoseconds, previous.MedianNanoseconds),
                    previous is null ? "[dim]new[/]" : Display.BytesChange(record.AllocatedBytes, previous.AllocatedBytes));
            }

            if (measured.Select(measurement => measurement.Answer).Distinct().Count() > 1)
            {
                table.Caption($"[red]The attempts at part {part.Key} disagree.[/]");
            }

            AnsiConsole.Write(table);
        }

        AnsiConsole.MarkupLine("[dim]Ratio: median over the fastest attempt with the first attempt's answer. Δ: since the last benchmark of the attempt.[/]");

        if (records.Count > 0)
        {
            History.Append(puzzle, records);
            AnsiConsole.MarkupLine($"[dim]Saved in {Markup.Escape(History.PathFor(puzzle))}[/]");
        }

        foreach ((Solution solution, Exception error) in failures)
        {
            Display.Failure(solution.Part, solution.Name, error);
        }

        return failures.Count == 0 ? 0 : 1;
    }

    private static string Ratio(double ratio, bool agrees) => ratio switch
    {
        _ when !agrees || !double.IsFinite(ratio) => "[dim]-[/]",
        <= 1 => "[green]1.00×[/]",
        < 10 => $"{ratio:0.00}×",
        _ => $"{ratio:0}×",
    };
}
