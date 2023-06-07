using System;
using UnityEngine.UI;

namespace Abg.Bindings
{
    public class UnityEngine_UI_SliderChangedStrategy : IChangeNotificationStrategy
    {
        public static readonly UnityEngine_UI_SliderChangedStrategy Default = new UnityEngine_UI_SliderChangedStrategy();
        
        public void Subscribe(object container, string property, Action onChange, ref Disposables disposables)
        {
            if (!(container is Slider inputField)) return;
            disposables += new Subscription(inputField, onChange);
        }

        private class Subscription : IDisposable
        {
            private readonly Slider field;
            private readonly Action onChange;

            public Subscription(Slider field, Action onChange)
            {
                this.field = field;
                this.onChange = onChange;
                field.onValueChanged.AddListener(Call);
                BindingDiagnostic.RegisterSubscription(this);
            }

            private void Call(float value)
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
                return $"{field}.{nameof(Slider.value)}";
            }
        }
    }
}