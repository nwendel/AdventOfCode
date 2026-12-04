namespace AdventOfCode.Common.Framework;

public record Day(
    int Year,
    int Number)
{
    public static Day Today
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (today.Month != 12)
            {
                throw new InvalidOperationException("Advent of Code is only available in December.");
            }

            return new(today.Year, today.Day);
        }
    }
}
