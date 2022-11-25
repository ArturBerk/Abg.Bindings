using System;

namespace Abg.Bindings
{
    public interface ICommand
    {
        bool IsEnabled { get; }
        event Action<bool> IsEnabledChanged;
        void Execute();
    }
}