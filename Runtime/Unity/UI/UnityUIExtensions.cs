using UnityEngine.UI;

namespace Abg.Bindings
{
    public static class UnityUIExtensions
    {
        public static void SetCommand(this Button button, ICommand command)
        {
            if (!button.TryGetComponent<ButtonCommandBinding>(out var commandBinding))
            {
                if (command == null) return;
                commandBinding = button.gameObject.AddComponent<ButtonCommandBinding>();
                commandBinding.Initialize(button);
            }

            commandBinding.Command = command;
        }
        
        public static ICommand GetCommand(this Button button)
        {
            if (!button.TryGetComponent<ButtonCommandBinding>(out var commandBinding))
                return null;
            return commandBinding.Command;
        }
    }
}