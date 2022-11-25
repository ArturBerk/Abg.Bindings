using System;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Abg.Bindings
{
    internal interface IParentPresenter
    {
        void Invalidate(string change);
    }

    internal class SubPresenter<TModel, TParent> : IParentPresenter
        where TParent : IParentPresenter
        where TModel : class
    {
        protected readonly TModel Model;
        protected readonly TParent Parent;

        public SubPresenter(TModel model, TParent parent)
        {
            Model = model;
            Parent = parent;
        }

        public void Invalidate(string change)
        {
            Parent.Invalidate(change);
        }
    }
    
    internal class SubStructPresenter<TParentModel, TModel, TParent> : IParentPresenter
        where TParent : IParentPresenter
        where TParentModel : class
        where TModel : struct
    {
        protected TModel Model;
        private readonly TParentModel parentModel;
        private readonly Action<TParentModel, TModel> modelSetter;
        protected readonly TParent Parent;

        public SubStructPresenter(
            TParentModel parentModel, 
            TModel model, Action<TParentModel, TModel> modelSetter, 
            TParent parent)
        {
            Model = model;
            this.parentModel = parentModel;
            this.modelSetter = modelSetter;
            Parent = parent;
        }

        public void Invalidate(string change)
        {
            modelSetter(parentModel, Model);
            Parent.Invalidate(change);
        }
    }

    internal class RootPresenter<T> : IParentPresenter
    {
        protected readonly T Model;
        protected readonly Object Container;

        public RootPresenter(T model, Object container)
        {
            Model = model;
            this.Container = container;
        }

        public void Invalidate(string change)
        {
            Undo.RecordObject(Container, change);
            EditorUtility.SetDirty(Container);
        }
    }
}