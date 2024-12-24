using System;

namespace Abg.Bindings
{
    public class ObservableChangeNotificationStrategy : IChangeNotificationStrategy
    {
        public static readonly ObservableChangeNotificationStrategy Default = new ObservableChangeNotificationStrategy();
        
        public void Subscribe(object container, string property, Action onChange, ref Disposables disposables)
        {
            if (!(container is IPropertyObservable propertyObservable)) return;
            disposables += new Subscription(propertyObservable, onChange, property);
        }

        private class Subscription : IDisposable
        {
            private readonly IPropertyObservable propertyObservable;
            private readonly Action onChange;
            private readonly string propertyName;

            public Subscription(IPropertyObservable propertyObservable, Action onChange, string propertyName)
            {
                this.propertyObservable = propertyObservable;
                this.onChange = onChange;
                this.propertyName = propertyName;
                if (this.propertyName.Contains('.'))
                    this.propertyName = this.propertyName.Substring(0, this.propertyName.IndexOf('.'));
                propertyObservable.PropertyChanged += OnPropertyChanged;
                BindingDiagnostic.RegisterSubscription(this);
            }

            private void OnPropertyChanged(string name)
            {
                if (name == propertyName) onChange();
            }

            public void Dispose()
            {
                propertyObservable.PropertyChanged -= OnPropertyChanged;
                BindingDiagnostic.UnregisterSubscription(this);
            }

            public override string ToString()
            {
                return $"{propertyObservable}.{propertyName}";
            }
        }
    }
}