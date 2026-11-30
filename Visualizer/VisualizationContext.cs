using System;
using System.Collections.Generic;
using System.Linq;

namespace Solutions;

public class VisualizationContext
{
    public bool IsComplete { get; private set; } = false;
    public bool IsUsingTestData { get; set; } = false;

    public int CurrentStep { get; set; } = 0;
    public int TotalSteps { get; set; } = 0;

    public VisualizationContext(bool testData)
    {
        IsUsingTestData = testData;
    }

    public void Complete(params object[] result)
    {
        if (IsComplete)
            return;
        IsComplete = true;
    }

    
}
