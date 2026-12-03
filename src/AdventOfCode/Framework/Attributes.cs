namespace AdventOfCode.Framework;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal sealed class PuzzleAttribute(int year, int day) : Attribute
{
    public int Year { get; } = year;

    public int Day { get; } = day;
}

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal sealed class PartAttribute(int part) : Attribute
{
    public int Part { get; } = part;
}
