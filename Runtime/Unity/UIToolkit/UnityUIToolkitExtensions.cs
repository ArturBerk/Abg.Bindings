using System;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public static class UnityUIToolkitExtensions
    {
        public static void SetCommand(this ClickableElement button, ICommand command)
        {
            if (button.Clickable is CommandClickable commandClickable) commandClickable.Command = command;
            else
            {
                var buttonClickable = new CommandClickable(button);
                buttonClickable.Command = command;
                button.Clickable = buttonClickable;
            }
        }

        public static ICommand GetCommand(this ClickableElement button)
        {
            if (button.Clickable is CommandClickable commandClickable) return commandClickable.Command;
            return null;
        }
        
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
            private VisualElement clickable;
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
                clickable.SetEnabled(obj);
            }

            public CommandClickable(VisualElement clickable) : base((Action)null)
            {
                this.clickable = clickable;
                clicked += OnClick;
            }

            private void OnClick()
            {
                command?.Execute();
            }
        }
    }
}