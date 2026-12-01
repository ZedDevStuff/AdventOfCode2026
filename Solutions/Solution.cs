using System;
using System.IO;
using System.Threading.Tasks;

namespace Solutions;

public abstract class Solution
{
    public int Day { get; init; }
    public string? Name { get; init; }
    protected readonly string? _input;
    protected readonly string? _testInput;

    public Solution(int day, string? name = null)
    {
        Day = day;
        Name = name;
        try
        {
            using Stream inputStream = typeof(Solution).Assembly.GetManifestResourceStream($"Solutions.Inputs.Day{day}.input.txt") ?? throw new FileNotFoundException($"Input file for day {day} not found.");
            using StreamReader reader = new StreamReader(inputStream);
            _input = reader.ReadToEnd();
            using Stream testInputStream = typeof(Solution).Assembly.GetManifestResourceStream($"Solutions.Inputs.Day{day}.test.txt") ?? throw new FileNotFoundException($"Test input file for day {day} not found.");
            using StreamReader testReader = new StreamReader(testInputStream);
            _testInput = testReader.ReadToEnd();
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("Could not read input files: " + ex.Message);
        }

    }
    protected string Input(bool testData) => testData ? _testInput ?? throw new InvalidOperationException("Test input is not available.") : _input ?? throw new InvalidOperationException("Input is not available.");
    public abstract Task ParseInputAsync(bool testData);
    public abstract Task<string> SolvePart1Async(bool testData);
    public abstract Task<string> SolvePart2Async(bool testData);

    public Task<string> SolveAsync(int part, bool testData)
    {
        return part switch
        {
            1 => SolvePart1Async(testData),
            2 => SolvePart2Async(testData),
            _ => throw new ArgumentException("Part must be either 1 or 2.", nameof(part)),
        };
    }
}
