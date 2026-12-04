namespace AdventOfCode.Common.Framework;

public record Example(
    Day Day,
    string Name,
    int Part,
    Input Input,
    string Expected)
{
    public Result Solve(ISolver solver)
        => Part switch
        {
            1 => solver.SolvePart1(Input),
            2 => solver.SolvePart2(Input),
            _ => throw new InvalidOperationException($"Invalid part: {Part}"),
        };
}
