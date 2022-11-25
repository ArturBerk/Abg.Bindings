using System;
using System.Collections.Generic;
using System.Threading;
using Abg.Properties;

namespace Abg.Bindings
{
    public class PropertySubscriber
    {
        public static void SubscribeOnChanges(object container, IProperty property, Action onChange, 
            IChangeNotificationStrategy strategy, ref Disposables disposables)
        {
            if (property is ISubProperty subProperty)
            {
                SubPropertySubscribeOnChanges(container, subProperty, onChange, strategy, ref disposables);
                return;
            }

            PropertySubscribeOnChanges(container, property, onChange, strategy, ref disposables);
        }

        internal static void PropertySubscribeOnChanges(object container, IProperty property, Action onChange, 
            IChangeNotificationStrategy strategy, ref Disposables disposables)
        {
            if (strategy != null)
            {
                strategy.Subscribe(container, property.Path[0].ToString(), onChange,
                    ref disposables);
            }
            else
            {
                foreach (IChangeNotificationStrategy sstrategy in ChangeNotification.Strategies)
                {
                    sstrategy.Subscribe(container, property.Path[0].ToString(), onChange,
                        ref disposables);
                }
            }
        }
        
        internal static void SubPropertySubscribeOnChanges(object container, ISubProperty property, Action onChange, 
            IChangeNotificationStrategy strategy, ref Disposables disposables)
        {
            disposables += new SubSubscription(container, property, onChange, strategy);
        }
    }

    internal class SubPropertySubscriber : ISubPropertyHandler
    {
        internal readonly Stack<SubSubscription> subSubscriptions = new Stack<SubSubscription>();
        
        public void Handle<TContainer, TValue>(SubProperty<TContainer, TValue> subProperty)
        {
            var subscription = subSubscriptions.Peek();
            if (subscription.Container == null) return;
            
            PropertySubscriber.PropertySubscribeOnChanges(subscription.Container, subProperty.ParentProperty, 
                subscription.OnChange, subscription.Strategy, ref subscription.SubDisposables);

            subProperty.ParentProperty.GetValue(subscription.Container, out var childContainer);
            PropertySubscriber.SubscribeOnChanges(childContainer, subProperty.ChildProperty, subscription.onChange,
                subscription.Strategy, ref subscription.SubDisposables);
        }
    }
    
    internal class SubSubscription : IDisposable
    {
        private static readonly ThreadLocal<SubPropertySubscriber> subscriber =
            new ThreadLocal<SubPropertySubscriber>(() => new SubPropertySubscriber());
        
        public readonly object Container;
        public readonly ISubProperty property;
        public Disposables SubDisposables;
        public readonly Action onChange;
        public readonly IChangeNotificationStrategy Strategy;

        public SubSubscription(object container, ISubProperty property, Action onChange, IChangeNotificationStrategy strategy)
        {
            Container = container;
            this.property = property;
            this.onChange = onChange;
            Strategy = strategy;
            Subscribe();
            BindingDiagnostic.RegisterSubscription(this);
        }

        private void Subscribe()
        {
            var subscriber = SubSubscription.subscriber.Value;
            try
            {
                subscriber.subSubscriptions.Push(this);
                property.Handle(subscriber);
            }
            finally
            {
                subscriber.subSubscriptions.Pop();
            }
        }

        public void OnChange()
        {
            SubDisposables.Dispose();
            Subscribe();
            onChange();
        }

        public void Dispose()
        {
            BindingDiagnostic.UnregisterSubscription(this);
            SubDisposables.Dispose();
        }
    }
}