using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;
using PopupWindow = UnityEditor.PopupWindow;

[assembly: UxmlNamespacePrefix("Abg.Bindings", "abg")]

namespace Abg.Bindings
{
    [CustomPropertyDrawer(typeof(TypeData))]
    internal class TypeDataDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var container = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    justifyContent = Justify.Center,
                    alignItems = Align.Center
                }
            };
            container.AddToClassList("unity-base-field");
            var label = new Label(property.displayName)
            {
                style = { flexGrow = 0 }
            };
            label.AddToClassList("unity-text-element");
            label.AddToClassList("unity-base-field__label");
            label.AddToClassList("unity-property-field__label");
            container.Add(label);
            SerializedProperty typeFullNameProperty = property.FindPropertyRelative("typeFullName");
            var stringValue = typeFullNameProperty.stringValue;
            var type = Type.GetType(stringValue);
            var valueLabel = new Label(type?.Name ?? "None")
            {
                style = { flexGrow = 1}
            };
            container.Add(valueLabel);
            var button = new Button()
            {
                style = { width = 18, height = 18},
                text = "<"
            };
            button.clickable = new Clickable(evt =>
            {
                var select = new SelectDataContextType(type =>
                {
                    typeFullNameProperty.stringValue = TypeData.GetFullName(type);
                    valueLabel.text = type?.Name ?? "None";
                    typeFullNameProperty.serializedObject.ApplyModifiedProperties();
                    container.GetFirstAncestorOfType<ITypeDataListener>()?.OnTypeDataChanged(property.propertyPath);
                });
                select.Width = 200;
                PopupWindow.Show(((VisualElement)evt.target).worldBound, select);
            });
            container.Add(button);

            return container;
        }
    }
    
    [CustomEditor(typeof(BindingBase), true)]
    internal class BindingGroupEditor : Editor, IDataContextTypeProvider, ITypeDataListener
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new TypeDataListener(this);
            
            var property = serializedObject.GetIterator();
            property.NextVisible(true);
            do
            {
                if (property.name == "container" || property.name == "bindings") continue;
                root.Add(new PropertyField(property));
            } while (property.NextVisible(false));
            
            var bindingRoot = (BindingBase)target;
            root.Add(new BindingContainerSimpleView
            {
                Presenter = new BindingContainerSimplePresenter(bindingRoot.bindings, target, this)
            });

            return root;
        }

        public Type DataContextType => ((BindingBase)target).dataContextType;

        private class TypeDataListener : VisualElement, ITypeDataListener
        {
            private ITypeDataListener listener;

            public TypeDataListener(ITypeDataListener listener)
            {
                this.listener = listener;
            }

            public void OnTypeDataChanged(string property)
            {
                listener.OnTypeDataChanged(property);
            }
        }

        public void OnTypeDataChanged(string property)
        {
            var binding = (BindingBase)target;
            ForwardDataContextType(binding, binding.dataContextType);
        }

        private void ForwardDataContextType(BindingBase bindingBase, TypeData dataContextType)
        {
            if (!bindingBase.ForwardDataContext || (bindingBase.dataContextPath != null && bindingBase.dataContextPath.Length > 0)) return;
            Transform bindingTransform = bindingBase.transform;
            for (int i = 0; i < bindingTransform.childCount; i++)
            {
                Transform child = bindingTransform.GetChild(i);
                var childBinding = child.GetComponent<BindingBase>();
                if (childBinding != null)
                {
                    Undo.RecordObject(childBinding, "Set DataContext type");
                    childBinding.dataContextType = dataContextType;
                    ForwardDataContextType(childBinding, dataContextType);
                }
            }
        }
    }

    internal interface ITypeDataListener
    {
        void OnTypeDataChanged(string property);
    }

    internal interface IDataContextTypeProvider
    {
        Type DataContextType { get; }
    }
}