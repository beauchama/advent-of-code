using AdventOfCode.Framework;

namespace AdventOfCode.App;

internal static class Display
{
    public static void Header(Puzzle puzzle, InputKind kind, string action)
        => AnsiConsole.Write(new Rule($"[bold yellow]{puzzle.Title}[/] · {action} [dim]({PuzzleInput.Describe(kind)})[/]").LeftJustified());

    public static bool CheckInput(Puzzle puzzle, InputKind kind)
    {
        if (PuzzleInput.IsReady(puzzle, kind))
        {
            return true;
        }

        string path = PuzzleInput.PathFor(puzzle, kind);
        AnsiConsole.MarkupLine($"[red]The {PuzzleInput.Describe(kind)} is missing or empty.[/] Paste it in [blue]{Markup.Escape(path)}[/]");
        if (kind == InputKind.Real)
        {
            string url = Site.InputUrl(puzzle.Year, puzzle.Day);
            AnsiConsole.MarkupLine($"[dim]Yours is at[/] [link]{url}[/]");
        }

        return false;
    }

    public static string Time(TimeSpan time) => Time(time.TotalNanoseconds);

    public static string Time(double nanoseconds) => nanoseconds switch
    {
        < 1e3 => $"{nanoseconds:0.0} ns",
        < 1e6 => $"{nanoseconds / 1e3:0.0} µs",
        < 1e9 => $"{nanoseconds / 1e6:0.00} ms",
        _ => $"{nanoseconds / 1e9:0.00} s",
    };

    public static string Bytes(double bytes) => bytes switch
    {
        < 1024 => $"{bytes:0} B",
        < 1024 * 1024 => $"{bytes / 1024:0.0} KB",
        _ => $"{bytes / (1024 * 1024):0.0} MB",
    };

    public static string TimeChange(double current, double previous)
    {
        double change = (current / previous) - 1;
        string text = change.ToString("+0%;-0%;0%", CultureInfo.InvariantCulture);

        return change switch
        {
            > 0.05 => $"[red]{text}[/]",
            < -0.05 => $"[green]{text}[/]",
            _ => $"[dim]{text}[/]",
        };
    }

    public static string BytesChange(double current, double previous)
    {
        double change = current - previous;
        return change switch
        {
            >= 1 => $"[red]+{Bytes(change)}[/]",
            <= -1 => $"[green]-{Bytes(-change)}[/]",
            _ => "[dim]=[/]",
        };
    }

    public static void Failure(int part, string attempt, Exception exception)
    {
        AnsiConsole.MarkupLine(
            $"[red]Part {part} · {Markup.Escape(attempt)}: [bold]{Markup.Escape(exception.GetType().Name)}[/]: {Markup.Escape(exception.Message)}[/]");

        IEnumerable<string> frames = (exception.StackTrace ?? "")
            .Split(Environment.NewLine)
            .TakeWhile(frame => !frame.Contains("AdventOfCode.Framework.", StringComparison.Ordinal));
        AnsiConsole.MarkupLine($"[dim]{Markup.Escape(string.Join(Environment.NewLine, frames))}[/]");
    }

    public static string Answer(string answer, bool agrees)
        => agrees ? $"[green]{Markup.Escape(answer)}[/]" : $"[red]{Markup.Escape(answer)}[/]";
}
