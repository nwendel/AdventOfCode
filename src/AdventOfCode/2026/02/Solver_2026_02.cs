namespace AdventOfCode._2026._02;

public class Solver_2026_02 : Solver<int[]>
{
    private const string _colors = "roygbv";

    protected override int[] ParseInput(Input input)
    {
        var parsed = input.Text
            .Where(_colors.Contains)
            .Select(c => _colors.IndexOf(c))
            .ToArray();
        return parsed;
    }

    protected override Result SolvePart1Core(int[] input)
    {
        var result = 0L;
        var current = 0;

        foreach (var target in input)
        {
            var distance = Math.Wrap(target - current, 1..(_colors.Length + 1));
            result += distance;
            current = target;
        }

        return result;
    }

    protected override Result SolvePart2Core(int[] input)
    {
        var lowestNonRed = input
            .Where(c => c != 0)
            .Min();
        var totalBack = _colors.Length - lowestNonRed;
        var result = _colors.Length * input.Length - totalBack;

        return result;
    }
}
