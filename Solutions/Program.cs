using System;
using System.CommandLine;
using System.Threading.Tasks;

namespace Solutions;

internal class Program
{
    static Task<int> Main(string[] args)
    {
        RootCommand rootCommand = new RootCommand("Advent Of Code 2026");

        Option<int> dayOption = new("--day", "-d")
        {
            Description = "The day of the challenge to run.",
            Required = true,
        };
        rootCommand.Add(dayOption);

        Option<int> partOption = new("--part", "-p")
        {
            Description = "The part of the challenge to run.",
            Required = true,
            Validators =
            {
                result =>
                {
                    if (result.GetValueOrDefault<int>() is not (1 or 2))
                    {
                        result.AddError("Part must be either 1 or 2.");
                    }
                }
            }
        };
        rootCommand.Add(partOption);

        Option<bool> testOption = new("--test", "-t")
        {
            Description = "Use the test input instead of the real input.",
        };
        rootCommand.Add(testOption);

        rootCommand.SetAction(result =>
        {
            int day = result.GetRequiredValue(dayOption);
            int part = result.GetRequiredValue(partOption);
            bool test = result.GetValue(testOption);
            return RunChallengeAsync(result, day, part, test);
        });

        return rootCommand.Parse(args).InvokeAsync();
    }

    private static async Task<int> RunChallengeAsync(ParseResult result, int day, int part, bool test)
    {
        return day switch
        {
            1 => await RunSolution(new Day1(), part, test),
            2 => await RunSolution(new Day2(), part, test),
            _ => throw new NotImplementedException($"Solution for day {day} is not implemented yet."),
        };

        static async Task<int> RunSolution(Solution solution, int part, bool test)
        {
            try
            {
                await solution.ParseInputAsync(test);
                Console.WriteLine(await solution.SolveAsync(part, test));
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error while running solution: {ex.Message}");
                return 1;
            }
        }
    }
}
