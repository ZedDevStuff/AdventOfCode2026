using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Solutions;

public class Day2() : Solution(2, "Fulminating Farmland")
{
    private readonly static char[] Colors = ['r', 'o', 'y', 'g', 'b', 'v'];
    private string _waypoints;
    public override async Task ParseInputAsync(bool testData)
    {
        _waypoints = Input(testData);
    }

    // This can definitely be improved
    public override async Task<string> SolvePart1Async(bool testData)
    {
        int location = 1;
        for(int i = 0;i < _waypoints.Length;)
        {
            while(true)
            {
                if (_waypoints[i] == Colors[location % Colors.Length])
                {

                    if (i == _waypoints.Length - 1)
                        break;
                    else
                    {
                        location++;
                        break;
                    }
                }
                location++;
            }
            i++;
        }
        return location.ToString();
    }

    public override async Task<string> SolvePart2Async(bool testData)
    {
        char[] rearranged = _waypoints.OrderBy(ColorValue).ToArray();
        int location = 1;
        char[] Colors = ['r', 'o', 'y', 'g', 'b', 'v'];

        for (int i = 0; i < rearranged.Length;)
        {
            while (true)
            {
                if (rearranged[i] == Colors[location % Colors.Length])
                {
                    if (i == rearranged.Length - 1)
                        break;
                    else
                    {
                        location++;
                        break;
                    }
                }
                location++;
            }
            i++;
        }
        return location.ToString();

        int ColorValue(char c) => c switch
        {
            'r' => 0,
            'v' => 1,
            'b' => 2,
            'g' => 3,
            'y' => 4,
            'o' => 5,
            _ => throw new ArgumentException($"Invalid color: {c}")
        };
    }
}