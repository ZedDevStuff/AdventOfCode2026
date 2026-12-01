using BenchmarkDotNet.Attributes;

using Solutions;

namespace Benchmarks;

public class SolutionBenchmark
{
    public Solution[] Solutions { get; } = [
        new Day1(),
    ];

    [GlobalSetup]
    public void Setup()
    {
        foreach (var solution in Solutions)
            solution.ParseInputAsync(false);
    }

    [ArgumentsSource(nameof(Solutions))]
    [Benchmark]
    public async Task ParseInput(Solution solution)
    {
        await solution.ParseInputAsync(false);
    }
    [ArgumentsSource(nameof(Solutions))]
    [Benchmark]
    public async Task SolvePart1(Solution solution)
    {
        await solution.SolvePart1Async(false);
    }
    [ArgumentsSource(nameof(Solutions))]
    [Benchmark]
    public async Task SolvePart2(Solution solution)
    {
        await solution.SolvePart2Async(false);
    }

}
