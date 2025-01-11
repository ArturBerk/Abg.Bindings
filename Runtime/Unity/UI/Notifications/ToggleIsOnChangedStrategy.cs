using System;
using TMPro;
using UnityEngine.UIElements;
using Toggle = UnityEngine.UI.Toggle;

namespace Abg.Bindings
{
    public class ToggleIsOnChangedStrategy : IChangeNotificationStrategy
    {
        public static readonly ToggleIsOnChangedStrategy Default = new ToggleIsOnChangedStrategy();
        
        public void Subscribe(object container, string property, Action onChange, ref Disposables disposables)
        {
            if (!(container is Toggle inputField) || property != "isOn") return;
            disposables += new Subscription(inputField, onChange);
        }

        private class Subscription : IDisposable
        {
            private readonly Toggle field;
            private readonly Action onChange;

            public Subscription(Toggle field, Action onChange)
            {
                this.field = field;
                this.onChange = onChange;
                field.onValueChanged.AddListener(Call);
                BindingDiagnostic.RegisterSubscription(this);
            }

            private void Call(bool value)
            {
                onChange();
            }

            public void Dispose()
            {
                field.onValueChanged.RemoveListener(Call);
                BindingDiagnostic.UnregisterSubscription(this);
            }

            public override string ToString()
            {
                return $"{field}.{nameof(Toggle.isOn)}";
            }
        }
    }
}