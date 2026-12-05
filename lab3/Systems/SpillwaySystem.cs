using Control;
using System;
using System.Collections.Generic;
using System.Text;

namespace HydroelecricPowerPlant.Systems
{
    public class SpillwaySystem : IAcutator
{
    public bool IsOn { get; private set; }
    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine("SpillwaySystem turned on.");
    }

    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine("SpillwaySystem turned off.");
    }
}
}
