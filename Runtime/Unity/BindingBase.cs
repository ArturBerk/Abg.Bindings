using System;
using Abg.Properties;
using UnityEngine;

namespace Abg.Bindings
{
    public interface IDataContextForwarder
    {
        object ForwardedDataContext { set; }
    }
    
    [DisallowMultipleComponent]
    public abstract class BindingBase : PropertyObservableBehaviour, IDataContextForwarder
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

        public object ForwardedDataContext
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
                OnDataContextChangingInternal(realDataContext, value);
                if (realDataContext != null) OnDataContextUnsetInternal(realDataContext);
                realDataContext = value;
                if (realDataContext != null) OnDataContextSetInternal(realDataContext);
                if (ForwardDataContext)
                    transform.ForwardDataContext(realDataContext);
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
                var transfer = PropertyTransferer.CreateTransfer(sourceProperty, realDataContextProperty, default);
                var binding = new TransferBinding(dataContext, this, transfer);
                realDataContextBinding = binding;

                PropertySubscriber.SubscribeOnChanges(dataContext, sourceProperty, binding.OnChange, null,
                    ref binding.subscriptions);

                binding.OnChange();
            }
        }

        private void OnDataContextChangingInternal(object oldDataContext, object newDataContext)
        {
            UnbindProperties();
            OnDataContextChanging(oldDataContext, newDataContext);
        }

        private void OnDataContextSetInternal(object dataContext)
        {
            if (isAlive)
            {
                BindProperties(dataContext);
            }
            OnDataContextSet(dataContext);
        }
        
        private void OnDataContextUnsetInternal(object dataContext)
        {
            OnDataContextUnset(dataContext);
        }

        protected virtual void Start()
        {
            isAlive = true;
            if (DataContext != null)
            {
                BindRealDataContext(DataContext);
                BindProperties(RealDataContext);
            }
        }

        private void OnDestroy()
        {
            UnbindProperties();
            realDataContextBinding?.Dispose();
            realDataContextBinding = null;
            if (RealDataContext != null)
            {
                OnDataContextChangingInternal(RealDataContext, null);
                OnDataContextUnsetInternal(RealDataContext);
            }
        }

        protected virtual void OnDataContextChanging(object oldDataContext, object newDataContext)
        {
        }

        protected virtual void OnDataContextSet(object dataContext)
        {
        }

        protected virtual void OnDataContextUnset(object dataContext)
        {
        }

        protected virtual void BindProperties(object dataContext)
        {
            bindings?.BindProperties(this, RealDataContext);
        }

        protected virtual void UnbindProperties()
        {
            bindings?.UnbindProperties();
        }

#if UNITY_EDITOR
        private void Reset()
        {
            bindings = DefaultBindings.Apply(bindings, gameObject);
        }
#endif
    }
}