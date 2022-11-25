using System;

namespace Abg.Bindings
{
    [Flags]
    public enum BindingDirection
    {
        None = 0,
        ToDestination = 0b01,
        ToSource = 0b10,
        TwoWay = 0b11
    }
}