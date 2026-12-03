using System.Text.RegularExpressions;
using AdventOfCode.Common.Framework;
using AdventOfCode.Common.Parsing;

namespace AdventOfCode.Tests.Examples;

public partial class ExampleTests
{
    private static readonly Dictionary<string, Example> _examples = ReadExamples()
        .ToDictionary(x => x.Name);

    public static IEnumerable<TheoryDataRow<string>> ExampleNames
        => _examples.Values
            .Select(example => new TheoryDataRow<string>(example.Name)
            .WithTestDisplayName(example.Name)
            .WithTrait("Day", $"{example.Day.Year}-{example.Day.Number:00}"));

    [Theory]
    [MemberData(nameof(ExampleNames))]
    public void Solve_Example_ReturnsExpectedAnswer(string name)
    {
        var example = _examples[name];
        var solver = CreateSolver(example.Day);
        var input = new Input(example.Input);

        var result = example.Part switch
        {
            1 => solver.SolvePart1(input),
            2 => solver.SolvePart2(input),
            _ => throw new InvalidOperationException($"Invalid part: {example.Part}"),
        };

        Assert.Equal(example.Expected, result.ToString());
    }

    private static ISolver CreateSolver(Day day)
    {
        var solverName = $"Solver_{day.Year}_{day.Number:00}";

        var solverType = typeof(ISolver).Assembly
            .GetTypes()
            .Single(x => x.Name == solverName && typeof(ISolver).IsAssignableFrom(x));

        return (ISolver)Activator.CreateInstance(solverType)!;
    }

    private static IEnumerable<Example> ReadExamples()
    {
        var directory = Path.GetFullPath("../../../../../src/AdventOfCode", AppContext.BaseDirectory);
        var inputFiles = Directory.GetFiles(directory, "Part*_Input.txt", SearchOption.AllDirectories);

        foreach (var inputFile in inputFiles.Order())
        {
            yield return ReadExample(inputFile);
        }
    }

    private static Example ReadExample(string inputFile)
    {
        var exampleName = Path.GetFileName(inputFile)[..^"_Input.txt".Length];

        var partMatch = PartRegex().Match(exampleName);
        if (!partMatch.Success)
        {
            throw new InvalidOperationException($"Example name must start with Part1_ or Part2_: {inputFile}");
        }

        var expectedFile = Path.Combine(Path.GetDirectoryName(inputFile)!, $"{exampleName}_Expected.txt");
        if (!File.Exists(expectedFile))
        {
            throw new InvalidOperationException($"Missing expected file for the example: {expectedFile}");
        }

        var day = ParseDay(inputFile);
        var part = int.Parse(partMatch.Groups[1].Value);
        var input = ReadInput(inputFile);
        var expected = File.ReadAllText(expectedFile).Trim();
        var name = $"{day.Year}-{day.Number:00} {exampleName} (expected {expected})";

        return new Example(name, day, part, input, expected);
    }

    private static string ReadInput(string inputFile)
    {
        var lines = File.ReadAllLines(inputFile).ToList();

        while (lines.Count > 0 && lines[^1] == "")
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return string.Join("\n", lines);
    }

    private static Day ParseDay(string file)
    {
        var dayDirectory = Directory.GetParent(file)!.Parent!;
        var yearDirectory = dayDirectory.Parent!;

        return new Day(int.Parse(yearDirectory.Name), int.Parse(dayDirectory.Name));
    }

    [GeneratedRegex(@"^Part([12])_", RegexOptions.IgnoreCase)]
    private static partial Regex PartRegex();

    private record Example(
        string Name,
        Day Day,
        int Part,
        string Input,
        string Expected);
}
