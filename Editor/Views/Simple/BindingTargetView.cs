using System.Collections.Generic;
using Abg.Bingings;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal class BindingTargetView : View<BindingTargetPresenter>
    {
        public new class UxmlFactory : UxmlFactory<BindingTargetView>
        {
            private readonly UxmlBoolAttributeDescription leftConnectorEnabled =
                new UxmlBoolAttributeDescription { name = "leftConnector", defaultValue = true };

            private readonly UxmlBoolAttributeDescription rightConnectorEnabled =
                new UxmlBoolAttributeDescription { name = "rightConnector", defaultValue = true };

            public override IEnumerable<UxmlAttributeDescription> uxmlAttributesDescription
            {
                get
                {
                    yield return leftConnectorEnabled;
                    yield return rightConnectorEnabled;
                }
            }

            public override VisualElement Create(IUxmlAttributes bag, CreationContext cc)
            {
                var visualElement = (BindingTargetView)base.Create(bag, cc);
                visualElement.IsLeftConnectorEnabled = leftConnectorEnabled.GetValueFromBag(bag, cc);
                visualElement.IsRightConnectorEnabled = rightConnectorEnabled.GetValueFromBag(bag, cc);
                return visualElement;
            }
        }

        // private readonly ObjectField targetField;
        //private readonly Label typeNameLabel;
        private readonly PathElement pathElement;

        public bool IsLeftConnectorEnabled
        {
            set { this.Q<VisualElement>("ConnectorLeft").visible = value; }
        }

        public bool IsRightConnectorEnabled
        {
            set { this.Q<VisualElement>("ConnectorRight").visible = value; }
        }

        public BindingTargetView()
        {
            this.AddToClassList("BackBox");
            Assets.TargetTemplate.CloneTree(this);

            // targetField = this.Q<ObjectField>("Target");
            // targetField.allowSceneObjects = true;
            // targetField.objectType = typeof(Object);

            pathElement = this.Q<PathElement>();
            pathElement.AddManipulator(new Clickable(OnElementClicked));

            this.AddManipulator(new ContextualMenuManipulator(SelectMenuBuilder));
            this.RegisterCallback<DragPerformEvent>(OnDrawPerformed);
            this.RegisterCallback<DragUpdatedEvent>(OnDrawUpdated);
        }

        protected override void OnPresenterDetached(BindingTargetPresenter presenter)
        {
            presenter.ComponentChanged -= PresenterOnComponentChanged;
        }

        protected override void OnPresenterAttached(BindingTargetPresenter presenter)
        {
            presenter.ComponentChanged += PresenterOnComponentChanged;
            PresenterOnComponentChanged(presenter.Target);
            //targetField.RegisterValueChangedCallback(OnValueChanged)
        }

        private void OnValueChanged(ChangeEvent<Object> evt)
        {
        }

        private void PresenterOnComponentChanged(Object component)
        {
            string gameObjectName = null;
            string targetName = component != null ? component.GetType().Name : "This";
            // targetField.value = component;
            if (component != null && Presenter.ContainerComponent != null)
            {
                switch (component)
                {
                    case GameObject go:
                        if (!ReferenceEquals(go, Presenter.ContainerComponent.gameObject))
                            gameObjectName = go.name;
                        break;
                    case Component c:
                        if (!ReferenceEquals(c.gameObject, Presenter.ContainerComponent.gameObject))
                            gameObjectName = c.gameObject.name;
                        break;
                }
            }

            if (gameObjectName != null)
                pathElement.SetValue($"{gameObjectName}.{targetName}");
            else 
                pathElement.SetValue(targetName);
        }

        private void OnElementClicked()
        {
            if (!Presenter.TryGetTargetGameObject(out var go)) return;
            Selection.SetActiveObjectWithContext(go, null);
        }

        private void OnDrawUpdated(DragUpdatedEvent evt)
        {
            if (DragAndDrop.objectReferences.Length > 0
                && Presenter.IsValidTargetObject(DragAndDrop.objectReferences[0]))
                DragAndDrop.visualMode = DragAndDropVisualMode.Link;
        }

        private void OnDrawPerformed(DragPerformEvent evt)
        {
            Presenter.SetTargetObject(DragAndDrop.objectReferences[0]);
        }

        private void SelectMenuBuilder(ContextualMenuPopulateEvent e)
        {
            if (!Presenter.TryGetTargetGameObject(out var targetGameObject)) return;
            e.menu.AppendAction("GameObject", Action, ActionStatusCallback, targetGameObject);
            foreach (var component in targetGameObject.GetComponents<Component>())
            {
                var componentTypeName = component.GetType().Name;
                e.menu.AppendAction(componentTypeName, Action, ActionStatusCallback, component);
            }
        }

        private DropdownMenuAction.Status ActionStatusCallback(DropdownMenuAction arg)
        {
            return DropdownMenuAction.Status.Normal;
        }

        private void Action(DropdownMenuAction action)
        {
            var component = (Object)action.userData;
            Presenter.Target = component;

            Presenter.Invalidate("Component changed");
        }
    }
}