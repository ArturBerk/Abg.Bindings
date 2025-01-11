using System;
using TMPro;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class TMP_InputFieldTextChangedStrategy : IChangeNotificationStrategy
    {
        public static readonly TMP_InputFieldTextChangedStrategy Default = new TMP_InputFieldTextChangedStrategy();
        
        public void Subscribe(object container, string property, Action onChange, ref Disposables disposables)
        {
            if (!(container is TMP_InputField inputField) || property != "text") return;
            disposables += new Subscription(inputField, onChange);
        }

        private class Subscription : IDisposable
        {
            private readonly TMP_InputField field;
            private readonly Action onChange;

            public Subscription(TMP_InputField field, Action onChange)
            {
                this.field = field;
                this.onChange = onChange;
                field.onValueChanged.AddListener(Call);
                BindingDiagnostic.RegisterSubscription(this);
            }

            private void Call(string value)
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
                return $"{field}.{nameof(TMP_InputField.text)}";
            }
        }
    }
}