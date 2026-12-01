using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Solutions;

public class Day1() : Solution(1, "Dusty Shed")
{
    private int[] _ids;
    public override async Task ParseInputAsync(bool testData)
    {
        _ids = Input(testData).Split('\n').Select(int.Parse).ToArray();
    }

    // TODO: Improve this without LINQ
    public override async Task<string> SolvePart1Async(bool testData)
    {
        Dictionary<int, int> idCounts = [];
        foreach (int id in _ids)
        {
            if(!idCounts.ContainsKey(id))
                idCounts[id] = 0;
            idCounts[id]++;
        }
        return idCounts.OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Aggregate(1, (acc, kvp) => acc * kvp.Key)
            .ToString();
    }
    // TODO: This one too, literally the same thing as part 1
    public override async Task<string> SolvePart2Async(bool testData)
    {
        Dictionary<int, int> idCounts = [];
        foreach (int id in _ids)
        {
            if (!idCounts.ContainsKey(id))
                idCounts[id] = 0;
            idCounts[id]++;
        }
        return idCounts.OrderBy(kvp => kvp.Value)
            .Take(3)
            .Aggregate(1, (acc, kvp) => acc * kvp.Key)
            .ToString();
    }
}
