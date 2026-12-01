namespace AdventOfCode._2026._01;

public class Solver_2026_01 : Solver<long[]>
{
    protected override long[] ParseInput(Input input)
    {
        var parsed = input.Lines.ToLongs()
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Select(x => x.Key)
            .ToArray();
        return parsed;
    }

    protected override Result SolvePart1Core(long[] input)
    {
        var result = input
            .Take(3)
            .Product();
        return result;
    }

    protected override Result SolvePart2Core(long[] input)
    {
        var result = input
            .TakeLast(3)
            .Product();
        return result;
    }
}
