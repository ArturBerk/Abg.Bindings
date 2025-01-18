using System;
using UnityEngine;

namespace Abg.Bindings
{
    public class Binding : BindingBase
    {
        [SerializeField] internal bool forwardDataContext = false;
        public override bool ForwardDataContext => forwardDataContext;
    }
    
    public abstract class Binding<T> : BindingBase
    {
        [SerializeField] internal bool forwardDataContext = false;
        public override bool ForwardDataContext => forwardDataContext;

        public new T DataContext 
		{
			get => (T)base.DataContext;
			set => base.DataContext = value;
		}

        protected override void OnDataContextChanging(object oldDataContext, object newDataContext)
        {
            if (oldDataContext != null && oldDataContext is not T)
                throw new Exception($"Can't cast {oldDataContext} to {typeof(T)}");
            if (newDataContext != null && newDataContext is not T)
                throw new Exception($"Can't cast {newDataContext} to {typeof(T)}");
            OnDataContextChanging((T)oldDataContext, (T)newDataContext);
        }

        protected override void OnDataContextUnset(object dataContext)
        {
            if (dataContext != null && dataContext is not T)
                throw new Exception($"Can't cast {dataContext} to {typeof(T)}");
            OnDataContextUnset((T)dataContext);
        }

        protected override void OnDataContextSet(object dataContext)
        {
            if (dataContext != null && dataContext is not T)
                throw new Exception($"Can't cast {dataContext} to {typeof(T)}");
            OnDataContextSet((T)dataContext);
        }
        
        protected virtual void OnDataContextChanging(T oldDataContext, T newDataContext)
        {
            base.OnDataContextChanging(oldDataContext, newDataContext);
        }

        protected virtual void OnDataContextUnset(T dataContext)
        {
        }

        protected virtual void OnDataContextSet(T dataContext)
        {
            base.OnDataContextSet(dataContext);
        }
    }
}