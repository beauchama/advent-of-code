using Microsoft.CodeAnalysis;

namespace AdventOfCode.Generators;

internal static class Diagnostics
{
    private const string Category = "AdventOfCode";

    public static readonly DiagnosticDescriptor PartOutsidePuzzle = new(
        "AOC001",
        "Part outside a puzzle",
        "'{0}' is marked [Part] but its class has no [Puzzle(year, day)]",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidSignature = new(
        "AOC002",
        "Invalid part signature",
        "'{0}' must be static, public or internal, not generic, take one string or ReadOnlySpan<char> and return a value",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidPart = new(
        "AOC003",
        "Invalid part number",
        "'{0}' is marked [Part({1})]: a puzzle has part 1 and part 2",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidDate = new(
        "AOC004",
        "Invalid puzzle date",
        "'{0}' is marked [Puzzle({1}, {2})]: years start at 2015 and days go from 1 to 25",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidPuzzleType = new(
        "AOC005",
        "Invalid puzzle class",
        "'{0}' must be public or internal and not generic",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DuplicatePuzzle = new(
        "AOC006",
        "Duplicate puzzle",
        "'{0}' and '{1}' are both marked [Puzzle({2}, {3})]",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}
