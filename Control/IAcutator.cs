using System;
using System.Collections.Generic;
using System.Text;

namespace Control;

public interface IAcutator
{
    bool IsOn { get; }
    void TurnOn();
    void TurnOff();
}
