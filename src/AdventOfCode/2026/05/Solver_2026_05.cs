namespace AdventOfCode._2026._05;

public partial class Solver_2026_05 : Solver<Button[]>
{
    protected override Button[] ParseInput(Input input)
    {
        var parsed = InputRegex.Matches(input.Text)
            .Select(x => ParseButton(x.Groups[1].Value))
            .ToArray();
        return parsed;
    }

    private static Button ParseButton(string text)
        => text switch
        {
            "oct" => new Button(ButtonKind.Octal),
            "bksp" => new Button(ButtonKind.Backspace),
            _ when text.StartsWith('*') => new Button(ButtonKind.Multiply, Number: long.Parse(text[1..])),
            _ when text.StartsWith('/') => new Button(ButtonKind.Divide, Number: long.Parse(text[1..])),
            _ when text.Contains("->") => new Button(ButtonKind.Replace, Text: text.Split("->")[0], ReplaceWith: text.Split("->")[1]),
            _ => new Button(ButtonKind.Append, Text: text),
        };

    protected override Result SolvePart1Core(Button[] input)
    {
        var reachable = new HashSet<long> { 0 };

        for (var count = 1; count <= 3; count++)
        {
            var sequences = Combinatorics.CartesianProduct(input, count);
            foreach (var buttons in sequences)
            {
                reachable.Add(Press(buttons, null));
            }
        }

        var result = reachable.Sum();
        return result;
    }

    protected override Result SolvePart2Core(Button[] input)
    {
        var search = new BreadthFirstSearch<long>(0);

        while (search.TryNext(out var value))
        {
            search.TryAdd(input, x => Press(x, value, 9999));
        }

        var result = search.Visited.Sum();
        return result;
    }

    private static long Press(Button[] buttons, long? maxValue)
    {
        var value = 0L;

        foreach (var button in buttons)
        {
            value = Press(button, value, maxValue);
        }

        return value;
    }

    private static long Press(Button button, long value, long? maxValue)
    {
        var newValue = button.Kind switch
        {
            ButtonKind.Append => long.Parse($"{(value == 0 ? "" : value)}{button.Text}"),
            ButtonKind.Multiply => value * button.Number,
            ButtonKind.Divide => value / button.Number,
            ButtonKind.Replace => long.Parse($"{value}".Replace(button.Text, button.ReplaceWith)),
            ButtonKind.Octal => long.Parse(Convert.ToString(value, 8)),
            ButtonKind.Backspace => value / 10,
        };

        return maxValue.HasValue && newValue > maxValue.Value
            ? value
            : newValue;
    }

    [GeneratedRegex(@"\[([^\]]+)\]")]
    private static partial Regex InputRegex { get; }
}

public enum ButtonKind
{
    Append,
    Multiply,
    Divide,
    Replace,
    Octal,
    Backspace,
}

public record Button(
    ButtonKind Kind,
    long Number = 0,
    string Text = "",
    string ReplaceWith = "");
