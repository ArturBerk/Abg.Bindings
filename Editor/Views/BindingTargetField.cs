using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal class BindingTargetField : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<BindingTargetField>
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
                var visualElement = (BindingTargetField)base.Create(bag, cc);
                visualElement.IsLeftConnectorEnabled = leftConnectorEnabled.GetValueFromBag(bag, cc);
                visualElement.IsRightConnectorEnabled = rightConnectorEnabled.GetValueFromBag(bag, cc);
                return visualElement;
            }
        }

        // private readonly ObjectField targetField;
        //private readonly Label typeNameLabel;
        private readonly PathElement pathElement;
        private SerializedProperty targetProperty;

        public bool IsLeftConnectorEnabled
        {
            set { this.Q<VisualElement>("ConnectorLeft").visible = value; }
        }

        public bool IsRightConnectorEnabled
        {
            set { this.Q<VisualElement>("ConnectorRight").visible = value; }
        }

        public BindingTargetField()
        {
            this.AddToClassList("BackBox");
            Assets.TargetTemplate.CloneTree(this);

            // targetField = this.Q<ObjectField>("Target");
            // targetField.allowSceneObjects = true;
            // targetField.objectType = typeof(Object);

            pathElement = this.Q<PathElement>();
            pathElement.AddManipulator(new Clickable(OnElementClicked));

            this.AddManipulator(new ContextualMenuManipulator(SelectMenuBuilder));
            this.RegisterCallback<DragPerformEvent>(OnDragPerformed);
            this.RegisterCallback<DragUpdatedEvent>(OnDragUpdated);

            this.RegisterCallback<AttachToPanelEvent>(OnAttachedToPanel);
        }

        private void OnAttachedToPanel(AttachToPanelEvent evt)
        {
            OnTargetChanged(targetProperty.objectReferenceValue);
        }

        public void SetSerializedProperty(SerializedProperty serializedProperty)
        {
            targetProperty = serializedProperty;
        }

        private void OnTargetChanged(Object target)
        {
            if (!this.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return;
            string gameObjectName = null;
            string targetName = target is Component ? target.GetType().Name : "GameObject";
            switch (target)
            {
                case GameObject go:
                    gameObjectName = go.name;
                    break;
                case Component c:
                    gameObjectName = c.gameObject.name;
                    break;
            }

            // targetField.value = component;
            if (target != null)
            {
                //foreach (Component containerComponent in bindingEditor.Containers)
                {
                    var containerComponent = bindingEditor.Container;
                    switch (target)
                    {
                        case GameObject go:
                            if (ReferenceEquals(go, containerComponent.gameObject))
                                gameObjectName = null;
                            break;
                        case Component c:
                            if (ReferenceEquals(c.gameObject, containerComponent.gameObject))
                                gameObjectName = null;
                            break;
                    }
                }
            }

            if (gameObjectName != null)
                pathElement.SetValue($"{gameObjectName}.{targetName}");
            else
                pathElement.SetValue(targetName);
        }

        private void OnElementClicked()
        {
            Object target = targetProperty.objectReferenceValue;
            if (target == null) return;
            Selection.SetActiveObjectWithContext(target, null);
        }

        private void OnDragUpdated(DragUpdatedEvent evt)
        {
            if (DragAndDrop.objectReferences.Length > 0 && IsValidTargetObject(DragAndDrop.objectReferences[0]))
                DragAndDrop.visualMode = DragAndDropVisualMode.Link;
        }

        private bool IsValidTargetObject(Object target)
        {
            if (!this.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return false;
            var container = bindingEditor.Container;
            var thisTransform = GetTransform(target);
            return thisTransform != null && container.transform.IsAncestorOf(thisTransform.transform);
        }

        private void OnDragPerformed(DragPerformEvent evt)
        {
            targetProperty.objectReferenceValue = DragAndDrop.objectReferences[0];
            targetProperty.serializedObject.ApplyModifiedProperties();
            OnTargetChanged(DragAndDrop.objectReferences[0]);
        }

        private void SelectMenuBuilder(ContextualMenuPopulateEvent e)
        {
            if (!this.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return;
            var targetGameObject = targetProperty.objectReferenceValue is Component c 
                ? c.gameObject : targetProperty.objectReferenceValue as GameObject;
            if (targetGameObject == null)
            {
                targetGameObject = bindingEditor.Container.gameObject;
            }
            e.menu.AppendAction("GameObject", Action, ActionStatusCallback, targetGameObject);
            foreach (var component in targetGameObject.GetComponents<Component>())
            {
                var componentTypeName = component.GetType().Name;
                e.menu.AppendAction(componentTypeName, Action, ActionStatusCallback, component);
            }
        }

        private Transform GetTransform(Object target)
        {
            switch (target)
            {
                case Component c:
                    return c.transform;
                case GameObject go:
                    return go.transform;
            }

            return null;
        }

        private DropdownMenuAction.Status ActionStatusCallback(DropdownMenuAction arg)
        {
            return DropdownMenuAction.Status.Normal;
        }

        private void Action(DropdownMenuAction action)
        {
            var component = (Object)action.userData;
            targetProperty.objectReferenceValue = component;
            targetProperty.serializedObject.ApplyModifiedProperties();
            OnTargetChanged(component);
        }
    }
}