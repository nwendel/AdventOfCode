namespace AdventOfCode._2026._04;

public class Solver_2026_04 : Solver<string[]>
{
    protected override string[] ParseInput(Input input)
    {
        var parsed = input.Lines
            .Select(x => x.Text)
            .ToArray();
        return parsed;
    }

    protected override Result SolvePart1Core(string[] input)
    {
        var result = input.Sum(x => FewestInstructions(x));
        return result;
    }

    protected override Result SolvePart2Core(string[] input)
    {
        var barcode = string.Concat(input);
        var result = FewestInstructions(barcode);
        return result;
    }

    private static long FewestInstructions(string barcode)
    {
        for (var count = 1; count < barcode.Length; count++)
        {
            if (CanRepeat(barcode, count))
            {
                return count;
            }
        }

        return barcode.Length;
    }

    private static bool CanRepeat(string barcode, int instructionCount)
    {
        var instructions = Enumerable.Repeat('?', instructionCount).ToArray();

        for (var ix = 0; ix < barcode.Length; ix++)
        {
            var color = barcode[ix];
            if (color == '?')
            {
                continue;
            }

            var instructionIx = ix % instructionCount;
            if (instructions[instructionIx] == '?')
            {
                instructions[instructionIx] = color;
            }
            else if (instructions[instructionIx] != color)
            {
                return false;
            }
        }

        return true;
    }
}
