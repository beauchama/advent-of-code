using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace AdventOfCode.Generators;

internal sealed record PuzzleModel(
    string TypeName,
    int Year,
    int Day,
    bool Registrable,
    LocationInfo? Location,
    EquatableArray<SolutionModel> Solutions,
    EquatableArray<DiagnosticInfo> Diagnostics);

internal sealed record SolutionModel(int Part, string MethodName, string AnswerType);

internal sealed record PathsModel(string Root, string Project);

internal sealed record LocationInfo(string FilePath, TextSpan Span, LinePositionSpan LineSpan)
{
    public static LocationInfo? From(Location? location)
    {
        return location?.SourceTree is null
            ? null
            : new LocationInfo(location.SourceTree.FilePath, location.SourceSpan, location.GetLineSpan().Span);
    }

    public Location ToLocation() => Location.Create(FilePath, Span, LineSpan);
}

internal sealed record DiagnosticInfo(DiagnosticDescriptor Descriptor, LocationInfo? Location, EquatableArray<string> Arguments)
{
    public static DiagnosticInfo Create(DiagnosticDescriptor descriptor, Location? location, params string[] arguments)
        => new(descriptor, LocationInfo.From(location), new EquatableArray<string>([.. arguments]));

    public Diagnostic ToDiagnostic() => Diagnostic.Create(Descriptor, Location?.ToLocation(), Arguments.Cast<object>().ToArray());
}
