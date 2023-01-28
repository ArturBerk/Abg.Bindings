using System;
using System.Linq;
using Abg.Properties;
using UnityEngine;
using UnityEngine.UI;

namespace Abg.Bindings
{
    [DisallowMultipleComponent]
    public abstract class BindingBase : PropertyObservableBehaviour
    {
        private static readonly IProperty<object> realDataContextProperty = new DelegateProperty<BindingBase, object>(
            new PropertyPath("RealDataContext"),
            (BindingBase container, out object value) => value = container.RealDataContext,
            (BindingBase container, in object value) => container.RealDataContext = value);

        [SerializeField] internal BindingContainer bindings;
        [SerializeField] internal TypeData dataContextType;
        [SerializeField] internal DataContextPath dataContextPath;
        private object forwardedDataContext;
        private object dataContext;
        private object realDataContext;
        private IDisposable realDataContextBinding;
        private bool isAlive;

        protected bool IsAlive => isAlive;

        public abstract bool ForwardDataContext { get; }

        internal object ForwardedDataContext
        {
            set
            {
                if (ReferenceEquals(forwardedDataContext, value)) return;
                forwardedDataContext = value;

                if (dataContext != null) return;
                if (isAlive) BindRealDataContext(forwardedDataContext);
            }
        }

        public object DataContext
        {
            get => dataContext ?? forwardedDataContext;
            set
            {
                if (ReferenceEquals(dataContext, value)) return;
                dataContext = value;

                if (isAlive)
                {
                    BindRealDataContext(DataContext);
                }
            }
        }

        private object RealDataContext
        {
            get => realDataContext;
            set
            {
                if (ReferenceEquals(realDataContext, value)) return;
                if (realDataContext != null)
                    OnDataContextChangingInternal(realDataContext, value);
                realDataContext = value;
                if (realDataContext != null)
                {
                    OnDataContextChangedInternal(realDataContext);
                    if (ForwardDataContext)
                        transform.ForwardDataContext(realDataContext);
                }
                else
                {
                    if (ForwardDataContext)
                        transform.ForwardDataContext(null);
                }
            }
        }

        private void BindRealDataContext(object dataContext)
        {
            realDataContextBinding?.Dispose();
            if (dataContext == null || dataContextPath.Elements == null || dataContextPath.Elements.Length == 0)
            {
                RealDataContext = dataContext;
            }
            else
            {
                IPropertyBag sourcePropertyBag = PropertyBags.InstanceForContainer(dataContext.GetType());
                if (sourcePropertyBag == null)
                    throw new Exception($"Property bag for type {dataContext.GetType()} not defined");
                var sourcePath = new PropertyPath(dataContextPath.Elements);
                var sourceProperty = sourcePropertyBag.GetProperty(sourcePath);
                var transfer = PropertyTransferer.CreateTransfer(sourceProperty, realDataContextProperty);
                var binding = new TransferBinding(dataContext, this, transfer);
                realDataContextBinding = binding;

                PropertySubscriber.SubscribeOnChanges(dataContext, sourceProperty, binding.OnChange, null,
                    ref binding.subscriptions);

                binding.OnChange();
            }
        }

        private void OnDataContextChangingInternal(object oldDataContext, object newDataContext)
        {
            bindings?.UnbindProperties();
            OnDataContextChanging(oldDataContext, newDataContext);
        }

        private void OnDataContextChangedInternal(object dataContext)
        {
            if (isAlive) bindings?.BindProperties(this, dataContext);
            OnDataContextChanged(dataContext);
        }

        protected virtual void Start()
        {
            isAlive = true;
            if (DataContext != null)
            {
                BindRealDataContext(DataContext);
                bindings?.BindProperties(this, DataContext);
            }
        }

        private void OnDestroy()
        {
            bindings?.UnbindProperties();
            realDataContextBinding?.Dispose();
            realDataContextBinding = null;
            OnDataContextChanging(DataContext, null);
        }

        protected virtual void OnDataContextChanging(object oldDataContext, object newDataContext)
        {
        }

        protected virtual void OnDataContextChanged(object dataContext)
        {
        }

        private void Reset()
        {
            if (gameObject.TryGetComponent<Button>(out var button))
            {
                if (bindings == null) bindings = new BindingContainer();
                var bindingDefinitions = bindings.BindingDefinitions.ToList();
                bindingDefinitions.Add(new BindingDefinition
                {
                    Direction = BindingDirection.ToDestination,
                    Target = button,
                    DestPropertyPath = new BindingPropertyPath { Elements = new[] { "command" } },
                    OneTime = true
                });
                bindings.BindingDefinitions = bindingDefinitions.ToArray();
            }
        }
    }
}