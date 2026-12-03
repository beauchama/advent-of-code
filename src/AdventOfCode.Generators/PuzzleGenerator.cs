using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace AdventOfCode.Generators;

[Generator(LanguageNames.CSharp)]
public sealed class PuzzleGenerator : IIncrementalGenerator
{
    private const string PuzzleAttribute = "AdventOfCode.Framework.PuzzleAttribute";
    private const string PartAttribute = "AdventOfCode.Framework.PartAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<PuzzleModel> puzzles = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                PuzzleAttribute,
                static (node, _) => node is ClassDeclarationSyntax,
                static (syntax, ct) => ReadPuzzle(syntax, ct));

        IncrementalValuesProvider<DiagnosticInfo> orphanParts = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                PartAttribute,
                static (node, _) => node is MethodDeclarationSyntax,
                static (syntax, _) => ReadOrphanPart(syntax))
            .Where(static diagnostic => diagnostic is not null)
            .Select(static (diagnostic, _) => diagnostic!);

        IncrementalValueProvider<PathsModel> paths = context.AnalyzerConfigOptionsProvider
            .Select(static (options, _) => ReadPaths(options.GlobalOptions));

        context.RegisterSourceOutput(puzzles.Collect(), static (output, puzzles) => EmitRegistry(output, puzzles));
        context.RegisterSourceOutput(orphanParts, static (output, diagnostic) => output.ReportDiagnostic(diagnostic.ToDiagnostic()));
        context.RegisterSourceOutput(paths, static (output, paths) => output.AddSource("AocPaths.g.cs", EmitPaths(paths)));
    }

    private static PuzzleModel ReadPuzzle(GeneratorAttributeSyntaxContext syntax, CancellationToken ct)
    {
        INamedTypeSymbol type = (INamedTypeSymbol)syntax.TargetSymbol;
        Location location = ((ClassDeclarationSyntax)syntax.TargetNode).Identifier.GetLocation();
        ImmutableArray<TypedConstant> arguments = syntax.Attributes[0].ConstructorArguments;
        int year = arguments.Length == 2 && arguments[0].Value is int y ? y : 0;
        int day = arguments.Length == 2 && arguments[1].Value is int d ? d : 0;

        ImmutableArray<DiagnosticInfo>.Builder diagnostics = ImmutableArray.CreateBuilder<DiagnosticInfo>();
        if (year < 2015 || day is < 1 or > 25)
            diagnostics.Add(DiagnosticInfo.Create(Diagnostics.InvalidDate, location, type.Name, Text(year), Text(day)));

        if (type.IsGenericType || !IsAccessible(type))
            diagnostics.Add(DiagnosticInfo.Create(Diagnostics.InvalidPuzzleType, location, type.Name));

        bool registrable = diagnostics.Count == 0;

        Compilation compilation = syntax.SemanticModel.Compilation;
        INamedTypeSymbol? spanOfChar = compilation.GetTypeByMetadataName("System.ReadOnlySpan`1")
            ?.Construct(compilation.GetSpecialType(SpecialType.System_Char));

        List<SolutionModel> solutions = [];
        foreach (IMethodSymbol method in type.GetMembers().OfType<IMethodSymbol>())
        {
            ct.ThrowIfCancellationRequested();

            AttributeData? part = method.GetAttributes().FirstOrDefault(static attribute => IsAttribute(attribute, PartAttribute));
            if (part is null)
                continue;

            Location? methodLocation = method.Locations.FirstOrDefault();
            int number = part.ConstructorArguments.Length == 1 && part.ConstructorArguments[0].Value is int n ? n : 0;

            if (number is not (1 or 2))
                diagnostics.Add(DiagnosticInfo.Create(Diagnostics.InvalidPart, methodLocation, method.Name, Text(number)));
            else if (!HasValidSignature(method, spanOfChar))
                diagnostics.Add(DiagnosticInfo.Create(Diagnostics.InvalidSignature, methodLocation, method.Name));
            else
                solutions.Add(new(number, method.Name, method.ReturnType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));
        }

        return new PuzzleModel(
            type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            year,
            day,
            registrable,
            LocationInfo.From(location),
            new EquatableArray<SolutionModel>([.. solutions.OrderBy(static solution => solution.Part)]),
            new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
    }

    private static DiagnosticInfo? ReadOrphanPart(GeneratorAttributeSyntaxContext syntax)
    {
        IMethodSymbol method = (IMethodSymbol)syntax.TargetSymbol;
        bool inPuzzle = method.ContainingType.GetAttributes().Any(static attribute => IsAttribute(attribute, PuzzleAttribute));

        return inPuzzle ? null : DiagnosticInfo.Create(Diagnostics.PartOutsidePuzzle, method.Locations.FirstOrDefault(), method.Name);
    }

    private static PathsModel ReadPaths(AnalyzerConfigOptions options)
    {
        options.TryGetValue("build_property.AocRoot", out string? root);
        options.TryGetValue("build_property.MSBuildProjectDirectory", out string? project);

        return new PathsModel(root ?? "", project ?? "");
    }

    private static bool IsAttribute(AttributeData attribute, string name)
        => attribute.AttributeClass?.ToDisplayString() == name;

    private static bool HasValidSignature(IMethodSymbol method, ITypeSymbol? spanOfChar)
        => method is { IsStatic: true, IsGenericMethod: false, ReturnsVoid: false, ReturnsByRef: false, ReturnsByRefReadonly: false }
        && method.Parameters.Length == 1
        && method.Parameters[0].RefKind == RefKind.None
        && (method.Parameters[0].Type.SpecialType == SpecialType.System_String
            || SymbolEqualityComparer.Default.Equals(method.Parameters[0].Type, spanOfChar))
        && !method.ReturnType.IsRefLikeType
        && IsAccessible(method);

    private static bool IsAccessible(ISymbol symbol)
    {
        for (ISymbol? current = symbol; current is not null and not INamespaceSymbol; current = current.ContainingSymbol)
        {
            if (current.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Internal or Accessibility.ProtectedOrInternal))
                return false;
        }

        return true;
    }

    private static void EmitRegistry(SourceProductionContext output, ImmutableArray<PuzzleModel> puzzles)
    {
        List<PuzzleModel> registered = [];
        foreach (PuzzleModel puzzle in puzzles.OrderBy(static puzzle => puzzle.Year).ThenBy(static puzzle => puzzle.Day))
        {
            foreach (DiagnosticInfo diagnostic in puzzle.Diagnostics)
                output.ReportDiagnostic(diagnostic.ToDiagnostic());

            if (!puzzle.Registrable)
                continue;

            PuzzleModel? first = registered.Find(other => other.Year == puzzle.Year && other.Day == puzzle.Day);
            if (first is null)
            {
                registered.Add(puzzle);
                continue;
            }

            output.ReportDiagnostic(Diagnostic.Create(
                Diagnostics.DuplicatePuzzle,
                puzzle.Location?.ToLocation(),
                DisplayName(first.TypeName),
                DisplayName(puzzle.TypeName),
                Text(puzzle.Year),
                Text(puzzle.Day)));
        }

        output.AddSource("PuzzleRegistry.g.cs", EmitRegistry(registered));
    }

    private static string EmitRegistry(List<PuzzleModel> puzzles)
    {
        StringBuilder code = new();
        code.AppendLine("// <auto-generated/>")
            .AppendLine("#nullable enable")
            .AppendLine()
            .AppendLine("namespace AdventOfCode.Framework;")
            .AppendLine()
            .AppendLine("internal static class PuzzleRegistry")
            .AppendLine("{")
            .AppendLine("    public static global::System.Collections.Generic.IReadOnlyList<global::AdventOfCode.Framework.Puzzle> All { get; } =")
            .AppendLine("    [");

        foreach (PuzzleModel puzzle in puzzles)
        {
            code.AppendLine($"        new global::AdventOfCode.Framework.Puzzle({Text(puzzle.Year)}, {Text(puzzle.Day)},")
                .AppendLine("        [");

            foreach (SolutionModel solution in puzzle.Solutions)
            {
                string method = $"{puzzle.TypeName}.{Identifier(solution.MethodName)}";
                code.AppendLine(
                    $"            new global::AdventOfCode.Framework.Solution<{solution.AnswerType}>("
                    + $"{Text(solution.Part)}, {Literal(solution.MethodName)}, static input => {method}(input)),");
            }

            code.AppendLine("        ]),");
        }

        return code.AppendLine("    ];")
            .AppendLine("}")
            .ToString();
    }

    private static string EmitPaths(PathsModel paths)
    {
        return new StringBuilder()
            .AppendLine("// <auto-generated/>")
            .AppendLine()
            .AppendLine("namespace AdventOfCode.Framework;")
            .AppendLine()
            .AppendLine("internal static class AocPaths")
            .AppendLine("{")
            .AppendLine($"    public const string Root = {Literal(paths.Root)};")
            .AppendLine($"    public const string Project = {Literal(paths.Project)};")
            .AppendLine("}")
            .ToString();
    }

    private static string DisplayName(string typeName) => typeName.Replace("global::", "");

    private static string Text(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Literal(string value) => SymbolDisplay.FormatLiteral(value, quote: true);

    private static string Identifier(string name)
        => SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None ? name : "@" + name;
}
