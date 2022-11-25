using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Abg.Bindings
{
    public class CollectionBinding : BindingBase
    {
        [SerializeField] private GameObject template;
        private IList sourceCollection;
        private readonly List<View> views = new List<View>();

        public override bool ForwardDataContext => false;

        public IList Collection
        {
            get => sourceCollection;
            set
            {
                if (ReferenceEquals(sourceCollection, value)) return;
                if (sourceCollection is ICollectionObservable co1) co1.OnChanged -= UpdateBinding;
                sourceCollection = value;
                if (sourceCollection is ICollectionObservable co2) co2.OnChanged += UpdateBinding;
                UpdateBinding();
                OnPropertyChanged();
            }
        }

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
                if (view.Binding != null) view.Binding.DataContext = null;
                DestroyView(view.Transform);
            }

            for (var index = 0; index < sourceCollection.Count; index++)
            {
                var item = sourceCollection[index];
                var existingViewIndex = IndexOfView(item);
                if (existingViewIndex == index) continue;
                if (existingViewIndex == -1)
                {
                    var newViewTransform = CreateView();
                    var newView = new View(newViewTransform, item);
                    if (newView.Binding != null) newView.Binding.DataContext = item;
                    views.Insert(index, newView);
                    
                    newView.Transform.SetSiblingIndex(index);
                }
                else
                {
                    var view = views[existingViewIndex];
                    views.RemoveAt(existingViewIndex);
                    views.Insert(index, view);
                    
                    view.Transform.SetSiblingIndex(index);
                }
            }
        }

        protected virtual Transform CreateView()
        {
            GameObject instantiate = Instantiate(template);
            Transform t = instantiate.transform;
            t.SetParent(transform);
            instantiate.SetActive(true);
            return t;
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

        private void DestroyView(Transform view)
        {
            Destroy(view.gameObject);
        }

        private void ClearViews()
        {
            foreach (View view in views)
            {
                if (view.Binding != null) view.Binding.DataContext = null;
                DestroyView(view.Transform);
            }
            views.Clear();
        }

        private void Reset()
        {
            bindings = new BindingContainer();
            bindings.BindingDefinitions = new BindingDefinition[]
            {
                new BindingDefinition
                {
                    Direction = BindingDirection.ToDestination,
                    DestPropertyPath = new BindingPropertyPath
                    {
                        Elements = new string[] {"Collection"}
                    }
                }
            };
        }

        private readonly struct View
        {
            public readonly Transform Transform;
            public readonly BindingBase Binding;
            public readonly object DataContext;

            public View(Transform transform, object dataContext) : this()
            {
                Transform = transform;
                DataContext = dataContext;
                Binding = transform.GetComponent<BindingBase>();
            }
        }
    }
}