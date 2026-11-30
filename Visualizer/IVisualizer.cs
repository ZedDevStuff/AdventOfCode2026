using System.Threading.Tasks;

using Prowl.PaperUI;

using Solutions;

namespace Visualizer;

public interface IVisualizer
{
    public int Day { get; }
    public string? Name { get; }
    public Task SolvePart1Async(VisualizationContext ctx);
    public void VisualizePart1(Paper paper, VisualizationContext ctx);
    public Task SolvePart2Async(VisualizationContext ctx);
    public void VisualizePart2(Paper paper, VisualizationContext ctx);
}
