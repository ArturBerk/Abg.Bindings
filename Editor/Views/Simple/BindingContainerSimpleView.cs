using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal class BindingContainerSimpleView : View<BindingContainerSimplePresenter>
    {
        public new class UxmlFactory : UxmlFactory<BindingContainerSimpleView> { }

        private static readonly string foldoutStateKey = "BindingContainerView_FoldoutState";
        private StyleSheet styleSheet;
        private readonly VisualElement definitionsContainer;
        private readonly Toggle bindingEnabledToggle;

        public BindingContainerSimpleView()
        {
            Assets.ContainerTemplate.CloneTree(this);

            var foldout = this.Q<Foldout>();
            foldout.value = EditorPrefs.GetBool(foldoutStateKey, true);
            foldout.RegisterValueChangedCallback(evt => EditorPrefs.SetBool(foldoutStateKey, evt.newValue));
            definitionsContainer = this.Q<VisualElement>("Container");

            this.Q<Button>("AddButton").clickable = new Clickable(OnAddClick);
            this.Q<Button>("DeleteButton").clickable = new Clickable(OnRemoveClick);

            style.flexDirection = FlexDirection.Column;
            AddToClassList("root");
            this.styleSheets.Add(Assets.ContainerStylesTemplate);
        }

        private void OnRemoveClick()
        {
            Presenter.RemoveActive();
            InvalidateDefinitions();
        }

        private void OnAddClick()
        {
            Presenter.Add(new BindingDefinition());
            InvalidateDefinitions();
        }

        private void InvalidateDefinitions()
        {
            definitionsContainer.Clear();
            foreach (var presenterDefinition in Presenter.Definitions)
            {
                definitionsContainer.Add(new BindingDefinitionSimpleView { Presenter = presenterDefinition });
            }
        }

        protected override void OnPresenterAttached(BindingContainerSimplePresenter presenter)
        {
            InvalidateDefinitions();
        }
    }
}