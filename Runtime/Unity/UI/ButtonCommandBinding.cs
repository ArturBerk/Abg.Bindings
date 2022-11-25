using UnityEngine;
using UnityEngine.UI;

namespace Abg.Bindings
{
    internal class ButtonCommandBinding : MonoBehaviour
    {
        private Button button;
        private ICommand command;

        public ICommand Command
        {
            get => command;
            set
            {
                if (command != null) command.IsEnabledChanged -= CommandOnIsEnabledChanged;
                command = value;
                enabled = command != null;
                if (command != null)
                {
                    command.IsEnabledChanged += CommandOnIsEnabledChanged;
                    CommandOnIsEnabledChanged(command.IsEnabled);
                }
                else
                {
                    CommandOnIsEnabledChanged(true);
                }
            }
        }

        private void CommandOnIsEnabledChanged(bool isEnabled)
        {
            button.interactable = isEnabled;
        }

        public bool IsEnabled
        {
            get => button.interactable;
            set => button.interactable = value;
        }

        public void Initialize(Button button)
        {
            this.button = button;
            this.hideFlags = HideFlags.HideInInspector;
            button.onClick.AddListener(OnClick);
        }

        private void OnDestroy()
        {
            Command = null;
            button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            if (command.IsEnabled) command.Execute();
        }
    }
}