using Control;
using System;
using System.Collections.Generic;
using System.Text;

namespace HydroelecricPowerPlant.Systems
{
    public class ExcitationSystem : IAcutator
{
    public bool IsOn { get; private set; }

    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine("ExcitationSystem turned on.");
    }

    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine("ExcitationSystem turned off.");
    }
}
}
