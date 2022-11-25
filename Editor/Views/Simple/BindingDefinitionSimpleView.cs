using System;
using Abg.Bingings;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal class BindingDefinitionSimpleView : View<BindingDefinitionSimplePresenter>
    {
        public new class UxmlFactory : UxmlFactory<BindingDefinitionSimpleView> { }
        
        private readonly BindingTargetView targetView;
        private readonly BindingPropertyPathSimpleView sourcePropertyPathView;
        private readonly BindingPropertyPathSimpleView destPropertyPathView;
        private readonly BindingDirectionView directionView;
    
        public BindingDefinitionSimpleView()
        {
            Assets.DefinitionSimpleTemplate.CloneTree(this);

            var destContainer = this.Q<VisualElement>("DestContainer");
            var sourceContainer = this.Q<VisualElement>("SourceContainer");

            targetView = destContainer.Q<BindingTargetView>();
            destPropertyPathView = destContainer.Q<BindingPropertyPathSimpleView>();
            sourcePropertyPathView = sourceContainer.Q<BindingPropertyPathSimpleView>();
            directionView = this.Q<BindingDirectionView>();
            
            RegisterCallback<MouseUpEvent>(Callback);
        }

        private void Callback(MouseUpEvent evt)
        {
            Presenter.IsActive = true;
        }

        protected override void OnPresenterDetached(BindingDefinitionSimplePresenter presenter)
        {
            presenter.IsActiveChanged -= PresenterOnIsActiveChanged;
            targetView.Presenter = null;
            sourcePropertyPathView.Presenter = null;
            destPropertyPathView.Presenter = null;
            directionView.Presenter = null;
            destPropertyPathView.ContainerTypeProvider = null;
        }

        protected override void OnPresenterAttached(BindingDefinitionSimplePresenter presenter)
        {
            targetView.Presenter = presenter.Target;
            sourcePropertyPathView.Presenter = presenter.SourcePropertyPath;
            destPropertyPathView.Presenter = presenter.DestPropertyPath;
            directionView.Presenter = presenter;
            presenter.IsActiveChanged += PresenterOnIsActiveChanged;
            PresenterOnIsActiveChanged(presenter.IsActive);
            destPropertyPathView.ContainerTypeProvider = new SceneContainerTypeProvider(presenter);
            sourcePropertyPathView.ContainerTypeProvider = new DataContextTypeProvider(presenter);
        }

        private void PresenterOnIsActiveChanged(bool state)
        {
            if (state)
                AddToClassList("Selected");
            else 
                RemoveFromClassList("Selected");
        }

        private class DataContextTypeProvider : IContainerTypeProvider
        {
            private readonly BindingDefinitionSimplePresenter presenter;

            public DataContextTypeProvider(BindingDefinitionSimplePresenter presenter)
            {
                this.presenter = presenter;
            }

            public Type GetContainerType()
            {
                return presenter.GetDataContextType();
            }
        }

        private class SceneContainerTypeProvider : IContainerTypeProvider
        {
            private readonly BindingDefinitionSimplePresenter presenter;

            public SceneContainerTypeProvider(BindingDefinitionSimplePresenter presenter)
            {
                this.presenter = presenter;
            }

            public Type GetContainerType()
            {
                return presenter.TryGetTargetObject(out var target) ? target.GetType() : null;
            }
        }
    }
}