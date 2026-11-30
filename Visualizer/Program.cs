using System;
using System.Linq;

using Prowl.OrigamiUI;
using Prowl.PaperUI;
using Prowl.Runtime;

using Solutions;

namespace Visualizer;

internal class Program : Game
{
    static void Main(string[] args)
    {
        Origami.SetTheme(OrigamiTheme.CreateDefaults());
        var game = new Program();
        Debug.LogToConsole = false;
        game.Run("AoC2026 - Visualizater", 800, 600);
    }

    private IVisualizer[] _visualizers = [];
    private IVisualizer? _selectedVisualizer = null;
    private VisualizationContext? _selectedVisualizerContext = null;
    private int _selectedPart = 1;

    public override void Initialize()
    {
        _visualizers = typeof(Program).Assembly.GetTypes().Where(t => typeof(IVisualizer).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface)
            .Select(t => (IVisualizer)Activator.CreateInstance(t)!)
            .OrderBy(s => s.Day)
            .ToArray();
    }

    public override void BeginGui(Paper paper)
    {
        Origami.BeginFrame(paper, Time.DeltaTime);
        if(_visualizers.Length == 0)
        {
            Origami.Label(paper, "noVisualizersFound", "No visualizers found.")
                .XL()
                .AlignCenter()
                .Show();
        }
        else
        {

        }
    }
    public override void EndGui(Paper paper)
    {
        Origami.EndFrame(paper);
    }

    private void DrawVisualizerList(Paper paper)
    {
        foreach (var solution in _visualizers)
        {
            Origami.Label(paper, $"day{solution.Day}", $"Day {solution.Day}{(solution.Name != null ? $" - {solution.Name}" : "")}")
                .LG()
                .Show();
        }
    }

    private void DrawVisualization(Paper paper, IVisualizer visualizer)
    {
        if(_selectedPart == 1)
            visualizer.VisualizePart1(paper, _selectedVisualizerContext!);
        else if(_selectedPart == 2)
            visualizer.VisualizePart2(paper, _selectedVisualizerContext!);
    }
}
