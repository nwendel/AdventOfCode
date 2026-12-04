namespace AdventOfCode.Common.Framework;

// Examples live in <year>/<dd>/Examples/ as Part<1|2>_<nn>_Input.txt and Part<1|2>_<nn>_Expected.txt
public static partial class ExampleReader
{
    public static Example[] ReadAll(string rootDirectory)
    {
        var result = Directory
            .GetFiles(rootDirectory, "Part*_Input.txt", SearchOption.AllDirectories)
            .Order()
            .Select(ReadExample)
            .ToArray();
        return result;
    }

    public static Example[] ReadDay(string rootDirectory, Day day)
    {
        var directory = Path.Combine(rootDirectory, $"{day.Year}", $"{day.Number:00}", "Examples");
        if (!Directory.Exists(directory))
        {
            return [];
        }

        var result = Directory
            .GetFiles(directory, "Part*_Input.txt")
            .Order()
            .Select(ReadExample)
            .ToArray();
        return result;
    }

    private static Example ReadExample(string inputFile)
    {
        var name = Path.GetFileName(inputFile)[..^"_Input.txt".Length];

        var partMatch = PartRegex().Match(name);
        if (!partMatch.Success)
        {
            throw new InvalidOperationException($"Example name must start with Part1_ or Part2_: {inputFile}");
        }

        var expectedFile = Path.Combine(Path.GetDirectoryName(inputFile)!, $"{name}_Expected.txt");
        if (!File.Exists(expectedFile))
        {
            throw new InvalidOperationException($"Missing expected file for the example: {expectedFile}");
        }

        var day = ParseDay(inputFile);
        var part = int.Parse(partMatch.Groups[1].Value);
        var input = ReadInput(inputFile);
        var expected = File.ReadAllText(expectedFile).Trim();

        return new Example(day, name, part, input, expected);
    }

    private static Input ReadInput(string inputFile)
    {
        var lines = File.ReadAllLines(inputFile).ToList();

        while (lines.Count > 0 && lines[^1] == "")
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return new Input(string.Join("\n", lines));
    }

    private static Day ParseDay(string file)
    {
        var dayDirectory = Directory.GetParent(file)!.Parent!;
        var yearDirectory = dayDirectory.Parent!;

        return new Day(int.Parse(yearDirectory.Name), int.Parse(dayDirectory.Name));
    }

    [GeneratedRegex(@"^Part([12])_", RegexOptions.IgnoreCase)]
    private static partial Regex PartRegex();
}
