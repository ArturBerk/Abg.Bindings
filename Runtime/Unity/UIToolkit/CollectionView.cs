using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Abg.Bindings;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class CollectionView : BindableElement, IBindingBarrier, IPropertyObservable
    {
        public new class UxmlFactory : UxmlFactory<CollectionView, UxmlTraits> { }
        public new class UxmlTraits : BindableElement.UxmlTraits { }

        private TemplateContainer template;
        private VisualElement templateContainer;
        private VisualElement elementsContainer;
        private IList sourceCollection;
        private List<View> views = new List<View>();

        public override VisualElement contentContainer => templateContainer ??= this.Q("TemplateContainer");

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
                PropertyChanged?.Invoke(nameof(Collection));
            }
        }

        public CollectionView()
        {
            templateContainer = new VisualElement
            {
                name = "TemplateContainer",
                style = { flexGrow = 0 }
            };
            elementsContainer = new VisualElement {name = "ElementsContainer"};
            hierarchy.Add(templateContainer);
            hierarchy.Add(elementsContainer);
            RegisterCallback<AttachToPanelEvent>(OnAttach);
        }

        private void OnAttach(AttachToPanelEvent evt)
        {
            templateContainer.style.display = DisplayStyle.None;
            template = templateContainer.Children().OfType<TemplateContainer>().FirstOrDefault();

            //throw new Exception("Template not found");
        }

        private void UpdateBinding()
        {
            if (sourceCollection == null || sourceCollection.Count == 0)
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
                if (view.VisualElement != null)
                {
                    hierarchy.RemoveAt(index);
                    view.VisualElement?.Unbind(true);
                }
            }

            for (var index = 0; index < sourceCollection.Count; index++)
            {
                var item = sourceCollection[index];
                var existingViewIndex = IndexOfView(item);
                if (existingViewIndex == index) continue;
                if (existingViewIndex == -1)
                {
                    var newViewTransform = CreateView();
                    var newView = new View(item, newViewTransform);
                    views.Insert(index, newView);
                    if (newView.VisualElement != null)
                    {
                        hierarchy.Insert(index, newView.VisualElement);
                        try
                        {
                            newView.VisualElement.Bind(item, true);
                        }
                        catch (Exception e)
                        {
                            Debug.LogException(e);
                        }
                    }
                }
                else
                {
                    var view = views[existingViewIndex];
                    views.RemoveAt(existingViewIndex);
                    views.Insert(index, view);

                    if (view.VisualElement != null)
                    {
                        hierarchy.RemoveAt(existingViewIndex);
                        hierarchy.Insert(index, view.VisualElement);
                    }
                }
            }
        }

        protected VisualElement CreateView()
        {
            if (template == null) return null;
            return template.templateSource.Instantiate();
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
            TemplateContainer t;
            
            foreach (View view in views)
            {
                view.VisualElement?.Unbind(true);
            }
            hierarchy.Clear();
            views.Clear();
        }
        
        public void Unbind()
        {
            Collection = null;
        }

        private struct View
        {
            public object DataContext;
            public VisualElement VisualElement;

            public View(object dataContext, VisualElement visualElement)
            {
                DataContext = dataContext;
                VisualElement = visualElement;
            }
        }

        public event Action<string> PropertyChanged;
    }
}