using System;
using UnityEditor;
using UnityEngine.UIElements;
using PopupWindow = UnityEditor.PopupWindow;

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
                    alignItems = Align.Center,
                    flexShrink = 1
                }
            };
            container.AddToClassList("unity-base-field");
            var label = new Label(property.displayName)
            {
                style = { flexGrow = 0, flexShrink = 0 }
            };
            label.AddToClassList("unity-text-element");
            label.AddToClassList("unity-base-field__label");
            label.AddToClassList("unity-property-field__label");
            container.Add(label);
            SerializedProperty typeFullNameProperty = property.FindPropertyRelative("typeFullName");
            var stringValue = typeFullNameProperty.stringValue;
            var type = Type.GetType(stringValue);
            var valueLabel = new TextField()
            {
                style = { flexGrow = 1, flexShrink = 1, flexWrap = Wrap.Wrap },
                value = type?.Name ?? "None",
                isReadOnly = true,
            };
            container.Add(valueLabel);
            var button = new Button()
            {
                style = { width = 18, height = 18, flexShrink = 0},
                text = "<"
            };
            button.clickable = new Clickable(evt =>
            {
                var select = new SelectDataContextType(type =>
                {
                    typeFullNameProperty.stringValue = TypeData.GetFullName(type);
                    valueLabel.value = type?.Name ?? "None";
                    typeFullNameProperty.serializedObject.ApplyModifiedProperties();
                    container.GetFirstAncestorOfType<IBindingEditorContextProvider>()?.OnTypeDataChanged(type);
                });
                select.Width = 200;
                PopupWindow.Show(((VisualElement)evt.target).worldBound, select);
            });
            container.Add(button);

            return container;
        }
    }
}