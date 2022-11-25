using System;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public static class UnityUIToolkitExtensions
    {
               
        public static void SetCommand(this Button button, ICommand command)
        {
            if (button.clickable is CommandClickable commandClickable) commandClickable.Command = command;
            else
            {
                var buttonClickable = new CommandClickable(button);
                button.clickable = buttonClickable;
                buttonClickable.Command = command;
            }
        }

        public static ICommand GetCommand(this Button button)
        {
            if (button.clickable is CommandClickable commandClickable) return commandClickable.Command;
            return null;
        }

        private class CommandClickable : Clickable
        {
            private Button button;
            private ICommand command;
            
            public ICommand Command
            {
                get => command;
                set
                {
                    if (ReferenceEquals(command, value)) return;
                    if (command != null) command.IsEnabledChanged -= CommandOnIsEnabledChanged;
                    command = value;
                    if (command != null) command.IsEnabledChanged += CommandOnIsEnabledChanged;
                }
            }

            private void CommandOnIsEnabledChanged(bool obj)
            {
                button.SetEnabled(obj);
            }

            public CommandClickable(Button button) : base((Action)null)
            {
                this.button = button;
                clicked += OnClick;
            }

            private void OnClick()
            {
                command?.Execute();
            }
        }
    }
}