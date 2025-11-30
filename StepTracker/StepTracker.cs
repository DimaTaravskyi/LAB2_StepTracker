using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StepTracker;

public class StepTracker
{
    private int _steps;

    public StepTracker()
    {
        _steps = 0;
    }

    public void AddSteps(int steps)
    {
        _steps += steps;
    }

    public int GetTotalSteps()
    {
        return _steps;
    }
}



