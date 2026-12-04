using AdventOfCode.Common.Framework;

namespace AdventOfCode.Tests.Solvers;

public class SolverTests
{
    private static readonly Dictionary<string, Example> _examples = ExampleReader
        .ReadAll(Path.GetFullPath("../../../../../src/AdventOfCode", AppContext.BaseDirectory))
        .ToDictionary(DisplayName);

    public static IEnumerable<TheoryDataRow<string>> ExampleNames
        => _examples
            .Select(x => new TheoryDataRow<string>(x.Key)
            .WithTestDisplayName(x.Key)
            .WithTrait("Day", $"{x.Value.Day.Year}-{x.Value.Day.Number:00}"));

    [Theory]
    [MemberData(nameof(ExampleNames))]
    public void Solve_Example_ReturnsExpectedAnswer(string name)
    {
        var example = _examples[name];
        var solver = CreateSolver(example.Day);

        var result = example.Solve(solver);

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

    private static string DisplayName(Example example)
        => $"{example.Day.Year}-{example.Day.Number:00} {example.Name} (expected {example.Expected})";
}
