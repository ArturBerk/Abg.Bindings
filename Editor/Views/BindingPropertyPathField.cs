using System;
using System.Collections.Generic;
using System.Linq;
using Abg.Properties;
using UnityEditor;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal interface IContainerTypeProvider
    {
        Type GetContainerType();
    }
    
    internal class BindingPropertyPathField : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<BindingPropertyPathField>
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
                var visualElement = (BindingPropertyPathField)base.Create(bag, cc);
                visualElement.IsLeftConnectorEnabled = leftConnectorEnabled.GetValueFromBag(bag, cc);
                visualElement.IsRightConnectorEnabled = rightConnectorEnabled.GetValueFromBag(bag, cc);
                return visualElement;
            }
        }
        
        private SerializedProperty serializedProperty;
        private SerializedProperty elementsProperty;

        private VisualElement container;
        
        private IContainerTypeProvider containerTypeProvider;
    
        public IContainerTypeProvider ContainerTypeProvider
        {
            get => containerTypeProvider;
            set => containerTypeProvider = value;
        }
    
        public bool IsLeftConnectorEnabled
        {
            set { this.Q<VisualElement>("ConnectorLeft").visible = value; }
        }
    
        public bool IsRightConnectorEnabled
        {
            set { this.Q<VisualElement>("ConnectorRight").visible = value; }
        }

        public string[] Elements
        {
            get
            {
                var items = new string[elementsProperty.arraySize];
                for (int i = 0; i < items.Length; i++)
                {
                    items[i] = elementsProperty.GetArrayElementAtIndex(i).stringValue;
                }

                return items;
            }
            set
            {
                elementsProperty.arraySize = value.Length;
                for (int i = 0; i < value.Length; i++)
                {
                    elementsProperty.GetArrayElementAtIndex(i).stringValue = value[i];
                }

                elementsProperty.serializedObject.ApplyModifiedProperties();
                // ElementsChanged?.Invoke(value);
            }
        }

        // public event Action<string[]> ElementsChanged;

        public BindingPropertyPathField()
        {
            Assets.PropertyPathTemplate.CloneTree(this);
            this.AddToClassList("BackBox");
            container = this.Q("Container");
            
            this.AddManipulator(new TextEditManipulator(
                new ManipulatorActivationFilter { button = 0, clickCount = 2 },
                () => string.Join(".", Elements), SetElementsText)
            );
        }

        public void SetSerializedProperty(SerializedProperty propertyPathProperty)
        {
            serializedProperty = propertyPathProperty;
            elementsProperty = propertyPathProperty.FindPropertyRelative(nameof(BindingPropertyPath.Elements));
            if (elementsProperty.arraySize == 0)
            {
                Elements = new[] { "self" };
            }

            PresenterOnElementsChanged(Elements);
        }
        
        private void SetElementsText(string elementsText)
        {
            var elements = elementsText
                .Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToArray();
            Elements = elements;
            PresenterOnElementsChanged(elements);
        }
        
        private void PresenterOnElementsChanged(string[] elements)
        {
            container.Clear();
            if (elements != null)
            {
                for (var index = 0; index < elements.Length; index++)
                {
                    var element = elements[index];
                    var pathElement = new PathElement();
                    pathElement.SetValue(element, index);
                    container.Add(pathElement);
                    if (index < elements.Length - 1)
                    {
                        var separator = new Label(".");
                        separator.AddToClassList("PathSeparator");
                        container.Add(separator);
                    }
    
                    pathElement.AddManipulator(new ContextMenuManipulator<PathElement>(
                        (element1, menu) => BuildContextMenuForIndex(menu, element1.Index)));
                }
            }
        }

        private void BuildContextMenuForIndex(DropdownMenu menu, int selectedElementIndex)
        {
            if (!this.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return;
            
            var containerType = containerTypeProvider?.GetContainerType();
            if (containerType == null) return;
    
            var elementIndex = selectedElementIndex;
            var propertyBag = PropertyBags.InstanceForContainer(containerType);
            var elements = Elements;
            while (elementIndex > 0)
            {
                var element = elements[selectedElementIndex - elementIndex];
                if (!propertyBag.TryGetProperty(element, out var property)) return;
                containerType = property.ValueType;
                propertyBag = PropertyBags.InstanceForContainer(containerType);
                --elementIndex;
            }
    
            foreach (var property in propertyBag.AllProperties)
            {
                var propertyName = property.Path.ToString();
                var propertyMenuPath = property.ContainerType == containerType 
                    ? propertyName
                    : property.ContainerType.Name + "/" + propertyName;
                menu.AppendAction(propertyMenuPath,
                    OnContextMenuAction,
                    arg => DropdownMenuAction.Status.Normal,
                    (propertyName, selectedElementIndex));
            }
        }
        
        private void OnContextMenuAction(DropdownMenuAction action)
        {
            var path = ((string, int))action.userData;
            var elements = Elements;
            Array.Resize(ref elements, path.Item2 + 1);
            elements[elements.Length - 1] = path.Item1;

            Elements = elements;
    
            PresenterOnElementsChanged(Elements);
            //Presenter.Invalidate("Property Path changed");
        }

        // public void GotoElement(int index)
        // {
        //     if (!TryGetBindingEditor(out var bindingEditor)) return;
        //
        //     var containerComponents = bindingEditor.Containers;
        //     if (containerComponents.Length == 0) return;
        //
        //     foreach (var containerComponent in containerComponents)
        //     {
        //         var found = false;
        //         var transform = containerComponent.transform;
        //         for (int i = 0; i < index + 1; i++)
        //         {
        //             var element = Elements[i];
        //             if (element == "this")
        //             {
        //                 found = true;
        //                 continue;
        //             }
        //             transform = transform.Find(element);
        //             if (transform == null)
        //             {
        //                 found = false;
        //                 break;
        //             }
        //         }
        //
        //         if (found)
        //         {
        //             Selection.SetActiveObjectWithContext(transform.gameObject, containerComponent);
        //             break;
        //         }
        //     }
        // }

        // public bool TryGetTargetGameObject(out GameObject target)
        // {
        //     if (!TryGetBindingEditor(out var bindingEditor))
        //     {
        //         target = null;
        //         return false;
        //     }
        //     return Parent.TryGetTargetGameObject(out target);
        // }
        //
        // public bool TryGetTargetObject(out Object target)
        // {
        //     if (!TryGetBindingEditor(out var bindingEditor))
        //     {
        //         target = null;
        //         return false;
        //     }
        //     return Parent.TryGetTargetObject(out target);
        // }
        //
        // public bool IsValidTargetObject(Object target)
        // {
        //     if (!TryGetBindingEditor(out var bindingEditor))
        //     {
        //         target = null;
        //         return false;
        //     }
        //     return Parent.IsValidTargetObject(obj);
        // }
        //
        // public void SetTargetObject(Object obj)
        // {
        //     if (!TryGetBindingEditor(out var bindingEditor)) return;
        //     Parent.SetTargetObject(obj);
        // }
    }
}