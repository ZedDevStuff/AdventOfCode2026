using BenchmarkDotNet.Attributes;

using Solutions;

namespace Benchmarks;

public class SolutionBenchmark
{
    private readonly Solution[] _solutions = [];

    [ArgumentsSource(nameof(_solutions))]
    [Benchmark]
    public void ParseInput(Solution solution)
    {
        solution.ParseInput();
    }
    [ArgumentsSource(nameof(_solutions))]
    [Benchmark]
    public void SolvePart1(Solution solution)
    {
        solution.SolvePart1();
    }
    [ArgumentsSource(nameof(_solutions))]
    [Benchmark]
    public void SolvePart2(Solution solution)
    {
        solution.SolvePart2();
    }

}
