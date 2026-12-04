namespace AdventOfCode._2026._03;

public class Solver_2026_03 : Solver<Matrix2<bool>>
{
    protected override Matrix2<bool> ParseInput(Input input)
    {
        var parsed = input.ToMatrix(c => c == '#');
        return parsed;
    }

    protected override Result SolvePart1Core(Matrix2<bool> input)
    {
        var result = 0L;

        foreach (var topLeft in input.Positions)
        {
            if (!input[topLeft])
            {
                continue;
            }

            var maxSize = Math.Min(input.Width - topLeft.X, input.Height - topLeft.Y) - 1;
            for (var size = 1; size <= maxSize; size++)
            {
                var square = new Rectangle2(topLeft, topLeft.Offset(size, size));

                if (square.Corners.All(x => HasTree(input, x)))
                {
                    result += 1;
                }
            }
        }

        return result;
    }

    protected override Result SolvePart2Core(Matrix2<bool> input)
    {
        var result = 0L;

        var trees = input.Positions
            .Where(position => input[position])
            .ToArray();

        foreach (var (corner1, corner2) in Combinatorics.Pairs(trees))
        {
            var deltaX = corner2.X - corner1.X;
            var deltaY = corner2.Y - corner1.Y;

            if (HasRotatedSquare(input, corner1, corner2, -deltaY, deltaX))
            {
                result += 1;
            }
        }

        return result / 2;
    }

    private static bool HasRotatedSquare(Matrix2<bool> input, Position2 corner1, Position2 corner2, long deltaX, long deltaY)
    {
        var corner3 = corner2.Offset(deltaX, deltaY);
        var corner4 = corner1.Offset(deltaX, deltaY);

        var result =
            HasTree(input, corner3) &&
            HasTree(input, corner4);
        return result;
    }

    private static bool HasTree(Matrix2<bool> input, Position2 position)
    {
        var result = input.Contains(position) && input[position];
        return result;
    }
}
