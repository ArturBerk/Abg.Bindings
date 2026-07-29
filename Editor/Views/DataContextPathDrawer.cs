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

            var textField = new TextField(property.displayName)
            {
                value = GetPath(elementsProperty) ?? "",
                isDelayed = true,
            };
            textField.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            textField.RegisterValueChangedCallback(evt => SetPath(elementsProperty, evt.newValue));
            textField.AddManipulator(new ContextMenuManipulator<VisualElement>(
                (element, menu) => BuildContextMenu(textField, elementsProperty, menu)));

            return textField;
        }
        
        private void BuildContextMenu(TextField target, SerializedProperty serializedProperty, DropdownMenu menu)
        {
            bool hasProperties = AppendPropertyActions(target, serializedProperty, menu);
            if (hasProperties)
                menu.AppendSeparator();
            menu.AppendAction("None",
                OnClearContextMenuAction,
                arg => DropdownMenuAction.Status.Normal, (serializedProperty, target));
        }

        private bool AppendPropertyActions(TextField target, SerializedProperty serializedProperty, DropdownMenu menu)
        {
            if (!target.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return false;
            var targetObject = bindingEditor.Container;
            if (targetObject.transform.parent == null) return false;
            var parentBinding = targetObject.transform.parent.GetComponentInParent<BindingBase>();
            if (parentBinding == null) return false;

            var containerType = BindingTypeResolver.Resolve(parentBinding);
            if (containerType == null) return false;

            var propertyBag = PropertyBags.InstanceForContainer(containerType);
            if (propertyBag == null) return false;

            bool any = false;
            foreach (var property in propertyBag.AllProperties)
            {
                var propertyName = property.Path.ToString();
                var propertyMenuPath = property.ContainerType == containerType
                    ? propertyName
                    : property.ContainerType.Name + "/" + propertyName;
                menu.AppendAction(propertyMenuPath,
                    OnContextMenuAction,
                    arg => DropdownMenuAction.Status.Normal, (serializedProperty, property, target));
                any = true;
            }
            return any;
        }

        private void OnClearContextMenuAction(DropdownMenuAction action)
        {
            var (serializedProperty, textField) = ((SerializedProperty, TextField))action.userData;
            SetPath(serializedProperty, null);
            textField.SetValueWithoutNotify("");

            if (!textField.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return;
            bindingEditor.OnTypeDataChanged(null);
        }

        private void OnContextMenuAction(DropdownMenuAction action)
        {
            var (serializedProperty, property, textField) = ((SerializedProperty, IProperty, TextField))action.userData;
            var propertyName = property.Path.ToString();
            SetPath(serializedProperty, propertyName);
            serializedProperty.serializedObject.ApplyModifiedProperties();
            textField.SetValueWithoutNotify(propertyName);

            if (!textField.TryGetAncestor(out IBindingEditorContextProvider bindingEditor)) return;
            bindingEditor.OnTypeDataChanged(null);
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

    }
}