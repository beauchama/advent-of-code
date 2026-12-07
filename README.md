# Advent of Code

Solutions to [Advent of Code](https://adventofcode.com/) in C#, on .NET 11, with a small framework to run them,
benchmark them and compare attempts.

## Run

`aoc` (`aoc.cmd` on Windows, `./aoc` on Linux) runs the app in Release, so benchmarks mean something.

```shell
aoc                     # the menu: every action below
aoc run 3               # day 3 of the latest year: every attempt once, checked against each other
aoc bench 3 -y 2026     # day 3 of 2026, measured and compared with the last benchmark
aoc history 3           # the past benchmarks of day 3
aoc new day             # the next day of the latest year: its class and empty input files
aoc new year 2027       # the folder of 2027 with its day 1
aoc open 3 --input      # the input of day 3 in the browser
aoc --help
```

`--example` (`-e`) runs `run`, `bench` and `history` on the example input.

## Solve a day

A day is a class marked `[Puzzle(year, day)]`. Each static method marked `[Part(1)]` or `[Part(2)]` is an attempt at
that part. It takes the input as a `string` or a `ReadOnlySpan<char>` and returns any type: `int`, `long`,
`string`…

```csharp
using AdventOfCode.Framework;

namespace AdventOfCode.Y2026;

[Puzzle(2026, 3)]
internal static class Day03
{
    [Part(1)]
    public static long Naive(string input) => input.Split('\n').Sum(long.Parse);

    [Part(1)]
    public static long Spans(ReadOnlySpan<char> input)
    {
        long sum = 0;
        foreach (Range line in input.Split('\n'))
            sum += long.Parse(input[line]);

        return sum;
    }

    [Part(2)]
    public static long Part2(string input) => throw new NotImplementedException();
}
```

`run` and `bench` call every attempt and flag in red the ones whose answer differs from the first. A part that
throws `NotImplementedException` shows "not done yet".

The culture rules (CA1304, CA1305, CA1311) are off: inputs are digits and letters. The one trap is a decimal: on a
machine in French, `double.Parse("1.5")` expects a comma, so pass `CultureInfo.InvariantCulture` there
(`System.Globalization` is a global using).

A source generator in `src/AdventOfCode.Generators` finds the days at compile time: no reflection, and each answer
keeps its type, so a `long` is never boxed. A mistake shows up as a compile error:

| Id     | Mistake                                                                       |
| ------ | ----------------------------------------------------------------------------- |
| AOC001 | `[Part]` in a class without `[Puzzle]`                                         |
| AOC002 | A part that isn't static, takes something else than one input, or returns void |
| AOC003 | A part other than 1 or 2                                                      |
| AOC004 | A year before 2015, or a day outside 1 to 25                                  |
| AOC005 | A puzzle class that is private or generic                                     |
| AOC006 | Two classes for the same day                                                  |

## Inputs

Paste the puzzle input in `inputs/<year>/dayNN.txt` and the example of the puzzle text in
`inputs/<year>/dayNN.example.txt`; `aoc new day` creates both, empty. Git ignores them: Advent of Code asks not to
publish inputs.

A part receives the input with `\n` line endings and no trailing newline.

## Benchmark

`bench` warms each attempt up for 300 ms, so tiered compilation has optimized it, then calls it for about a second
and shows:

- **Median**: the time of a call. Calls shorter than 10 µs are timed in batches, since a `Stopwatch` tick is 100 ns
  on Windows.
- **Allocated**: the bytes allocated per call, on every thread.
- **Samples**: how many times it was timed, 10,000 at most. A batch counts as one.
- **Ratio**: the median over the fastest attempt that finds the same answer as the first one.
- **Δ time**, **Δ alloc**: the change since the last benchmark of that attempt, on the same machine, in the same
  build and on the same input.

Each benchmark is appended to `history/<year>/dayNN.jsonl`, which git ignores: the numbers depend on the machine.

It's a quick benchmark, made to compare attempts while solving. For numbers to publish, use
[BenchmarkDotNet](https://benchmarkdotnet.org/).

## How it works

- **No reflection.** The generator writes `PuzzleRegistry` (every day and its attempts, called directly) and
  `AocPaths` (the folders, from MSBuild). System.Text.Json writes the history's serializer at compile time.
  `IsAotCompatible` turns on the trimming and AOT analyzers, which warn on any reflection that slips in; that's why
  a failure is printed by hand rather than with Spectre's `WriteException`, which needs dynamic code (IL3050).
- **Incremental generator.** Its models are records compared by value, with `EquatableArray<T>` for their lists and
  `LocationInfo` instead of `Location`, which would keep the whole compilation alive: an edit that changes no puzzle
  reuses the last output.
- **Benchmark.** The warm-up lets tiered compilation recompile each attempt with full optimizations (after 30 calls,
  in the background), and a full GC runs before measuring, so a collection left over from the warm-up doesn't land
  in the numbers. The warm-up also sizes the batches: they double until one lasts 10 µs.

## Conventions

The style is Khaos's: `.editorconfig` and `rules/*.editorconfig`, enforced by the build (`EnforceCodeStyleInBuild`),
with .NET's analyzers at `latest-all` and Roslynator. Explicit types, file-scoped namespaces, no comment in the code.
To list every warning and suggestion:

```shell
dotnet format AdventOfCode.slnx --verify-no-changes --severity info
```

## Layout

```text
src/AdventOfCode/              the app
  2026/DayNN.cs                the solutions, one folder per year
  App/                         the menu, the commands and the tables
  Framework/                   attributes, benchmark, inputs, history, scaffolding
src/AdventOfCode.Generators/   the source generator
rules/                         the analyzer rules
inputs/                        the puzzle inputs
history/                       the benchmarks
artifacts/                     the build output
```
