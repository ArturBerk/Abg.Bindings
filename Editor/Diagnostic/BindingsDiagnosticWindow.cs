using System;
using System.Collections.Generic;
using System.Linq;
using Abg.Bindings;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Abg.Bingings
{
    public class BindingsDiagnosticWindow : EditorWindow
    {
        private List<Sub> subscriptions;
        private Label countLabel;
        private VisualElement container;

        [MenuItem("Window/Analysis/Abg.Bindings")]
        public static void OpenDemoManual()
        {
            GetWindow<BindingsDiagnosticWindow>().Show();
        }

        private void OnEnable()
        {
            subscriptions = BindingDiagnostic.Subscriptions.Select(s => new Sub(s)).ToList();
            var toolbar = new VisualElement();
            toolbar.style.flexDirection = FlexDirection.Row;
            rootVisualElement.Add(toolbar);

            toolbar.Add(countLabel = new Label(subscriptions.Count.ToString()));
            toolbar.Add(new Button(DisposeAll)
            {
                text = "Dispose",
                style = { flexGrow = 0, flexShrink = 0}
            });
            container = new VisualElement();
            var scrollView = new ScrollView(ScrollViewMode.Vertical)
            {
                style = { flexGrow = 1 }
            };
            scrollView.Add(container);
            rootVisualElement.Add(scrollView);

            BindingDiagnostic.SubscriptionAdded += OnSubscriptionAdded;
            BindingDiagnostic.SubscriptionRemoved += OnSubscriptionRemoved;
        }

        private void DisposeAll()
        {
            for (var index = subscriptions.Count - 1; index >= 0; index--)
            {
                var subscription = subscriptions[index];
                subscription.Subscription.Dispose();
            }
        }

        private void OnSubscriptionAdded(IDisposable obj)
        {
            var item = new Sub(obj);
            subscriptions.Add(item);

            var view = new SubscriptionView
            {
                Sub = item
            };
            container.Add(view);
            countLabel.text = subscriptions.Count.ToString();
        }

        private void OnSubscriptionRemoved(IDisposable obj)
        {
            var item = new Sub(obj);
            subscriptions.Remove(item);
            foreach (SubscriptionView view in container.Children().OfType<SubscriptionView>())
            {
                if (!view.Sub.Equals(item)) continue;
                container.Remove(view);
                break;
            }
            countLabel.text = subscriptions.Count.ToString();
        }

        private void OnDisable()
        {
            subscriptions = null;

            BindingDiagnostic.SubscriptionAdded -= OnSubscriptionAdded;
            BindingDiagnostic.SubscriptionRemoved -= OnSubscriptionRemoved;
        }

        private void BindItem(VisualElement arg1, int arg2)
        {
            if (arg2 >= subscriptions.Count) return;
            var label = (SubscriptionView)arg1;
            label.Sub = subscriptions[arg2];
        }

        private VisualElement MakeItem()
        {
            return new SubscriptionView();
        }

        private struct Sub : IEquatable<Sub>
        {
            public IDisposable Subscription;
            public int CreateFrame;

            public Sub(IDisposable disposable)
            {
                Subscription = disposable;
                CreateFrame = Time.frameCount;
            }

            public bool Equals(Sub other)
            {
                return Equals(Subscription, other.Subscription);
            }

            public override bool Equals(object obj)
            {
                return obj is Sub other && Equals(other);
            }

            public override int GetHashCode()
            {
                return (Subscription != null ? Subscription.GetHashCode() : 0);
            }
        }

        private class SubscriptionView : VisualElement
        {
            private Sub sub;
            private readonly Label label;
            private readonly VisualElement generation;

            public Sub Sub
            {
                get => sub;
                set
                {
                    sub = value;
                    Random.InitState(value.CreateFrame);
                    generation.style.backgroundColor = Random.ColorHSV(0, 1);
                    label.text = value.Subscription.ToString();
                }
            }

            public SubscriptionView()
            {
                style.flexDirection = FlexDirection.Row;
                Add(generation = new VisualElement());
                generation.style.marginRight = 5;
                generation.style.marginLeft = 5;
                generation.style.width = 20;
                generation.style.height = 20;
                Add(label = new Label());
            }
        }
    }
}