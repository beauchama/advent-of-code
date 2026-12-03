namespace AdventOfCode.Framework;

internal sealed class Puzzle(int year, int day, IReadOnlyList<Solution> solutions)
{
    public static int LatestYear => PuzzleRegistry.All.Count > 0 ? PuzzleRegistry.All[^1].Year : DateTime.Today.Year;

    public int Year => year;

    public int Day => day;

    public IReadOnlyList<Solution> Solutions => solutions;

    public string Title => $"{year} · Day {day:00}";

    public static Puzzle? Find(int year, int day)
        => PuzzleRegistry.All.FirstOrDefault(puzzle => puzzle.Year == year && puzzle.Day == day);
}

internal abstract class Solution(int part, string name)
{
    public int Part => part;

    public string Name => name;

    public abstract Attempt Run(string input);

    public abstract Measurement Measure(string input);
}

internal sealed class Solution<TAnswer>(int part, string name, Func<string, TAnswer> solve) : Solution(part, name)
{
    public override Attempt Run(string input) => Benchmark.Once(solve, input);

    public override Measurement Measure(string input) => Benchmark.Measure(solve, input);
}
