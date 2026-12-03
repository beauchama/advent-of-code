using System.Text.Json;
using System.Text.Json.Serialization;

namespace AdventOfCode.Framework;

internal sealed record BenchRecord(
    DateTimeOffset Date,
    string Machine,
    string Build,
    InputKind Input,
    int Part,
    string Attempt,
    string Answer,
    long Calls,
    double MedianNanoseconds,
    double MinNanoseconds,
    double AllocatedBytes)
{
    public bool Matches(BenchRecord other)
        => Machine == other.Machine && Build == other.Build && Input == other.Input && Part == other.Part && Attempt == other.Attempt;
}

internal static class History
{
#if DEBUG
    public const string Build = "Debug";
#else
    public const string Build = "Release";
#endif

    public static string PathFor(Puzzle puzzle)
        => Path.Combine(AocPaths.Root, "history", puzzle.Year.ToString(CultureInfo.InvariantCulture), $"day{puzzle.Day:00}.jsonl");

    public static IReadOnlyList<BenchRecord> Load(Puzzle puzzle)
    {
        string path = PathFor(puzzle);
        if (!File.Exists(path))
        {
            return [];
        }

        List<BenchRecord> records = [];
        foreach (string line in File.ReadLines(path))
        {
            if (!string.IsNullOrWhiteSpace(line) && JsonSerializer.Deserialize(line, HistoryJson.Default.BenchRecord) is { } record)
            {
                records.Add(record);
            }
        }

        return records;
    }

    public static void Append(Puzzle puzzle, IEnumerable<BenchRecord> records)
    {
        string path = PathFor(puzzle);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.AppendAllLines(path, records.Select(record => JsonSerializer.Serialize(record, HistoryJson.Default.BenchRecord)));
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, UseStringEnumConverter = true)]
[JsonSerializable(typeof(BenchRecord))]
internal sealed partial class HistoryJson : JsonSerializerContext;
