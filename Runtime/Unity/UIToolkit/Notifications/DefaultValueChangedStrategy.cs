using System;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class DefaultValueChangedStrategy : IChangeNotificationStrategy
    {
        public static readonly DefaultValueChangedStrategy Default = new DefaultValueChangedStrategy();

        public void Subscribe(object container, string property, Action onChange, ref Disposables disposables)
        {
            switch (container)
            {
                case INotifyValueChanged<string> field:
                    disposables += new Subscription<string>(field, onChange);
                    break;
                case INotifyValueChanged<bool> field:
                    disposables += new Subscription<bool>(field, onChange);
                    break;
                case INotifyValueChanged<int> field:
                    disposables += new Subscription<int>(field, onChange);
                    break;
                case INotifyValueChanged<float> field:
                    disposables += new Subscription<float>(field, onChange);
                    break;
                case INotifyValueChanged<double> field:
                    disposables += new Subscription<double>(field, onChange);
                    break;
            }
        }

        private class Subscription<T> : IDisposable
        {
            private readonly INotifyValueChanged<T> field;
            private readonly Action onChange;

            public Subscription(INotifyValueChanged<T> field, Action onChange)
            {
                this.field = field;
                this.onChange = onChange;
                field.RegisterValueChangedCallback(Call);
                BindingDiagnostic.RegisterSubscription(this);
            }

            private void Call(ChangeEvent<T> evt)
            {
                onChange();
            }

            public void Dispose()
            {
                field.UnregisterValueChangedCallback(Call);
                BindingDiagnostic.UnregisterSubscription(this);
            }

            public override string ToString()
            {
                return $"{field}.{nameof(INotifyValueChanged<T>.value)}";
            }
        }
    }
}