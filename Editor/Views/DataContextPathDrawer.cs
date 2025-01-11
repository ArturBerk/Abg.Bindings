using System;
using System.Linq;
using System.Text;
using Abg.Properties;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [CustomPropertyDrawer(typeof(DataContextPath))]
    public class DataContextPathDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var elementsProperty = property.FindPropertyRelative("Elements");
            EditorGUI.LabelField(position, label, new GUIContent(GetPath(elementsProperty, "None")));
        }

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var elementsProperty = property.FindPropertyRelative("Elements");
            
            var textField = new LabelField(property.displayName, GetPath(elementsProperty));
            // textField.isReadOnly = true;
            // textField.value = GetPath(elementsProperty);
            
            // textField.RegisterValueChangedCallback(evt =>
            // {
            //     SetPath(elementsProperty, evt.newValue);
            // });
            
            textField.FieldArea.AddManipulator(new TextEditManipulator(
                new ManipulatorActivationFilter { button = 0, clickCount = 2 },
                () => GetPath(elementsProperty), s =>
                {
                    SetPath(elementsProperty, s);
                    textField.text = GetPath(elementsProperty);
                })
            );
            textField.FieldArea.AddManipulator(new ContextMenuManipulator<VisualElement>(
                (element1, menu) => BuildContextMenu(textField, elementsProperty, menu)));
            
            return textField;
        }
        
        private void BuildContextMenu(LabelField target, SerializedProperty serializedProperty, DropdownMenu menu)
        {
            if (!target.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return;
            var targetObject = bindingEditor.Container;
            if (targetObject.transform.parent == null) return;
            var parentBinding = targetObject.transform.parent.GetComponentInParent<BindingBase>();

            var containerType = (Type)parentBinding.dataContextType;
            if (containerType == null) return;
    
            var propertyBag = PropertyBags.InstanceForContainer(containerType);
    
            foreach (var property in propertyBag.AllProperties)
            {
                var propertyName = property.Path.ToString();
                var propertyMenuPath = property.ContainerType == containerType 
                    ? propertyName
                    : property.ContainerType.Name + "/" + propertyName;
                menu.AppendAction(propertyMenuPath,
                    OnContextMenuAction,
                    arg => DropdownMenuAction.Status.Normal, (serializedProperty, property, target));
            }
        }
        
        private void OnContextMenuAction(DropdownMenuAction action)
        {
            var (serializedProperty, property, labelField) = ((SerializedProperty, IProperty, LabelField))action.userData;
            var propertyName = property.Path.ToString();
            SetPath(serializedProperty, propertyName);
            serializedProperty.serializedObject.ApplyModifiedProperties();
            labelField.text = propertyName;
            
            if (!labelField.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return;
            bindingEditor.DataContextType = property.ValueType;
        }

        private void SetPath(SerializedProperty elementsProperty, string elementsText)
        {
            if (elementsText == null)
            {
                elementsProperty.arraySize = 0;
                elementsProperty.serializedObject.ApplyModifiedProperties();

                return;
            }
            
            var elements = elementsText
                .Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToArray();
            
            elementsProperty.arraySize = elements.Length;
            for (int i = 0; i < elements.Length; i++)
            {
                elementsProperty.GetArrayElementAtIndex(i).stringValue = elements[i];
            }

            elementsProperty.serializedObject.ApplyModifiedProperties();
        }

        private string GetPath(SerializedProperty elementsProperty, string defaultValue = null)
        {
            var value = defaultValue;
            if (elementsProperty.arraySize == 1)
            {
                value = elementsProperty.GetArrayElementAtIndex(0).stringValue;
            }
            else if (elementsProperty.arraySize > 1)
            {
                var sb = new StringBuilder();
                for (int i = 0; i < elementsProperty.arraySize; i++)
                {
                    if (i > 0)
                        sb.Append('.');
                    sb.Append(elementsProperty.GetArrayElementAtIndex(i).stringValue);
                }

                value = sb.ToString();
            }

            return value;
        }

        private class LabelField : BaseField<bool>
        {
            private readonly Label labelField;

            public Label Field => labelField;

            public VisualElement FieldArea => this.Q("FieldArea");

            public string text
            {
                get => labelField.text;
                set => labelField.text = value;
            }

            public LabelField(string label, string text) : base(label, BuildFieldArea(text))
            {
                labelField = this.Q<Label>("FieldLabel");
            }

            private static VisualElement BuildFieldArea(string text)
            {
                var area = new VisualElement {name = "FieldArea"};
                area.styleSheets.Add(Assets.BindingDrawerStyles);
                area.AddToClassList("BackBox");
                area.AddToClassList("PropertyPath");
                var label = new Label(text)
                {
                    name = "FieldLabel",
                    style = { minHeight = 14}
                };
                label.AddToClassList("PathSeparator");
                area.Add(label);
                return area;
            }
        } 
    }
}