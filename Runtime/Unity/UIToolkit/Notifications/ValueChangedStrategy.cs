using System;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class ValueChangedStrategy<T> : IChangeNotificationStrategy
    {
        public static readonly ValueChangedStrategy<T> Default = new ValueChangedStrategy<T>();

        public void Subscribe(object container, string property, Action onChange, ref Disposables disposables)
        {
            if (!(container is INotifyValueChanged<T> inputField)) return;
            disposables += new Subscription(inputField, onChange);
        }

        private class Subscription : IDisposable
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

    public class StringValueChangedStrategy : ValueChangedStrategy<string>
    {
    }

    public class FloatValueChangedStrategy : ValueChangedStrategy<float>
    {
    }

    public class IntValueChangedStrategy : ValueChangedStrategy<int>
    {
    }
}