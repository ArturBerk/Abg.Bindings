using System;

namespace Abg.Bindings
{
    public class DelegateCommand : ICommand
    {
        private bool isEnabled = true;
        private readonly Action action;

        public bool IsEnabled
        {
            get => isEnabled;
            set
            {
                if (isEnabled == value) return;
                isEnabled = value;
                IsEnabledChanged?.Invoke(isEnabled);
            }
        }

        public event Action<bool> IsEnabledChanged;

        public DelegateCommand(Action action)
        {
            this.action = action;
        }

        public void Execute()
        {
            action();
        }
    }
}