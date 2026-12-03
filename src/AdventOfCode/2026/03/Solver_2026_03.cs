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
                var topRight = topLeft.Offset(size, 0);
                var bottomLeft = topLeft.Offset(0, size);
                var bottomRight = topLeft.Offset(size, size);

                if (input[topRight] && input[bottomLeft] && input[bottomRight])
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
            var edgeX = corner2.X - corner1.X;
            var edgeY = corner2.Y - corner1.Y;

            if (HasRotatedSquare(input, corner1, corner2, -edgeY, edgeX))
            {
                result += 1;
            }

            if (HasRotatedSquare(input, corner1, corner2, edgeY, -edgeX))
            {
                result += 1;
            }
        }

        return result / 4;
    }

    private static bool HasRotatedSquare(Matrix2<bool> input, Position2 corner1, Position2 corner2, long sideX, long sideY)
    {
        var corner3 = corner2.Offset(sideX, sideY);
        var corner4 = corner1.Offset(sideX, sideY);

        var result =
            input.Contains(corner3) &&
            input[corner3] &&
            input.Contains(corner4) &&
            input[corner4];
        return result;
    }
}
