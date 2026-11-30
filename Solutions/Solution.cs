using System;
using System.IO;
using System.Threading.Tasks;

namespace Solutions;

public abstract class Solution
{
    public int Day { get; init; }
    public string? Name { get; init; }
    private readonly string? _input;
    private readonly string? _testInput;

    public Solution(int day, string? name = null)
    {
        Day = day;
        Name = name;
        try
        {
            _input = File.ReadAllText($"Inputs/Day{day}/input.txt");
            _testInput = File.ReadAllText($"Inputs/Day{day}/test.txt");
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("Could not read input files: " + ex.Message);
        }

    }

    public abstract Task ParseInputAsync();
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
