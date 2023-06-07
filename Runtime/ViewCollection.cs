using System;
using System.Collections.Generic;

namespace Abg.Bindings
{
    public abstract class ViewCollection<TDataContext, TView>
    {
        private IReadOnlyList<TDataContext> sourceCollection;
        private readonly List<ViewContainer> views = new List<ViewContainer>();

        public IReadOnlyList<TDataContext> SourceCollection
        {
            get => sourceCollection;
            set
            {
                if (sourceCollection is ICollectionObservable co1) 
                    co1.OnChanged -= OnChanged; 
                sourceCollection = value;
                ClearViews();
                if (sourceCollection == null) return;
                if (sourceCollection is ICollectionObservable co2)
                {
                    co2.OnChanged += OnChanged;
                }
                UpdateBinding();
            }
        }

        private void OnChanged()
        {
            UpdateBinding();
        }

        protected abstract TView CreateAndBindView(TDataContext dataContext);
        protected abstract void DestroyView(TView view);
        protected abstract void UpdateViewIndex(TView view, int index);

        private void UpdateBinding()
        {
            //Debug.Log("UpdateBinding from " + sourceCollection);

            if (sourceCollection.Count == 0)
            {
                ClearViews();
                return;
            }

            for (var index = views.Count - 1; index >= 0; index--)
            {
                var view = views[index];
                var existingIndex = IndexOfItem(view.DataContext);
                if (existingIndex != -1) continue;

                views.RemoveAt(index);
                DestroyView(view.View);
            }

            for (var index = 0; index < sourceCollection.Count; index++)
            {
                var item = sourceCollection[index];
                var existingViewIndex = IndexOfView(item);
                if (existingViewIndex == index) continue;
                if (existingViewIndex == -1)
                {
                    var newView = CreateAndBindView(item);
                    var newViewContainer = new ViewContainer(newView, item);
                    views.Add(newViewContainer);
                    UpdateViewIndex(newViewContainer.View, index);
                }
                else
                {
                    var view = views[existingViewIndex];
                    views.RemoveAt(existingViewIndex);
                    views.Insert(index, view);
                    UpdateViewIndex(view.View, index);
                }
            }
        }

        private int IndexOfView(object viewDataContext)
        {
            for (var index = 0; index < views.Count; index++)
            {
                if (Equals(views[index].DataContext, viewDataContext)) return index;
            }

            return -1;
        }

        private int IndexOfItem(object viewDataContext)
        {
            for (var index = 0; index < sourceCollection.Count; index++)
            {
                if (Equals(sourceCollection[index], viewDataContext)) return index;
            }

            return -1;
        }

        private void ClearViews()
        {
            foreach (ViewContainer view in views)
            {
                DestroyView(view.View);
            }

            views.Clear();
        }

        private readonly struct ViewContainer
        {
            public readonly TView View;
            public readonly TDataContext DataContext;

            public ViewContainer(TView view, TDataContext dataContext)
            {
                View = view;
                DataContext = dataContext;
            }
        }
    }

    public class DelegateViewCollection<TDataContext, TView> : ViewCollection<TDataContext, TView>
    {
        private readonly Func<TDataContext, TView> createAndBindView;
        private readonly Action<TView> destroyView;
        private readonly Action<TView, int> updateViewIndex;

        public DelegateViewCollection(Func<TDataContext, TView> createAndBindView,
            Action<TView> destroyView, Action<TView, int> updateViewIndex = null)
        {
            this.createAndBindView = createAndBindView;
            this.destroyView = destroyView;
            this.updateViewIndex = updateViewIndex;
        }
        
        protected override TView CreateAndBindView(TDataContext dataContext)
        {
            return createAndBindView(dataContext);
        }

        protected override void DestroyView(TView view)
        {
            destroyView(view);
        }

        protected override void UpdateViewIndex(TView view, int index)
        {
            updateViewIndex?.Invoke(view, index);
        }
    }
}