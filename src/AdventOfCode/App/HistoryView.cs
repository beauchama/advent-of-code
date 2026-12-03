using AdventOfCode.Framework;

namespace AdventOfCode.App;

internal static class HistoryView
{
    private const int Shown = 10;

    public static int Show(Puzzle puzzle, InputKind kind)
    {
        Display.Header(puzzle, kind, "history");

        List<BenchRecord> records = [.. History.Load(puzzle).Where(record => record.Machine == Environment.MachineName && record.Build == History.Build && record.Input == kind)];
        if (records.Count == 0)
        {
            AnsiConsole.MarkupLine($"[yellow]No benchmark yet on {Markup.Escape(Environment.MachineName)} in {History.Build}.[/] Run bench first.");
            return 0;
        }

        foreach (IGrouping<int, BenchRecord> part in records.GroupBy(record => record.Part).OrderBy(part => part.Key))
        {
            Table table = new Table()
                .Title($"[bold]Part {part.Key}[/]")
                .AddColumn("Attempt")
                .AddColumn("Date")
                .AddColumn("Answer")
                .AddColumn(new TableColumn("Median").RightAligned())
                .AddColumn(new TableColumn("Allocated").RightAligned())
                .AddColumn(new TableColumn("Δ time").RightAligned())
                .AddColumn(new TableColumn("Δ alloc").RightAligned());

            foreach (IGrouping<string, BenchRecord> attempt in part.GroupBy(record => record.Attempt))
            {
                BenchRecord? previous = null;
                List<BenchRecord> all = [.. attempt];
                for (int i = 0; i < all.Count; i++)
                {
                    BenchRecord record = all[i];
                    if (i >= all.Count - Shown)
                    {
                        table.AddRow(
                            Markup.Escape(record.Attempt),
                            $"{record.Date.LocalDateTime:yyyy-MM-dd HH:mm}",
                            Markup.Escape(record.Answer),
                            Display.Time(record.MedianNanoseconds),
                            Display.Bytes(record.AllocatedBytes),
                            previous is null ? "[dim]-[/]" : Display.TimeChange(record.MedianNanoseconds, previous.MedianNanoseconds),
                            previous is null ? "[dim]-[/]" : Display.BytesChange(record.AllocatedBytes, previous.AllocatedBytes));
                    }

                    previous = record;
                }
            }

            AnsiConsole.Write(table);
        }

        AnsiConsole.MarkupLine(
            $"[dim]The last {Shown} benchmarks of each attempt on {Markup.Escape(Environment.MachineName)}, in {History.Build}. Δ: since the benchmark above.[/]");
        return 0;
    }
}
