using System;
using System.Collections.Generic;
using System.Text;

namespace Sensors.Entities;

public class AcutatorState
{
    public string Topic { get; set; } = "";
    public bool IsOn { get; set; }
    public string Reason { get; set; } = "";
    public DateTimeOffset ChangedAtUtc { get; set; }
}
