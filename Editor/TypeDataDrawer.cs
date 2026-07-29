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
            var typeFullNameProperty = property.FindPropertyRelative("typeFullName");
            var field = new TypeDataField(property.displayName, typeFullNameProperty);
            return field;
        }

        private class TypeDataField : BaseField<string>
        {
            public TypeDataField(string label, SerializedProperty typeFullNameProperty)
                : base(label, BuildInput(out var valueLabel, out var button))
            {
                AddToClassList(alignedFieldUssClassName);

                var type = Type.GetType(typeFullNameProperty.stringValue);
                valueLabel.value = type?.Name ?? "None";
                SetValueWithoutNotify(typeFullNameProperty.stringValue);

                button.clickable = new Clickable(evt =>
                {
                    var select = new SelectDataContextType(selectedType =>
                    {
                        var fullName = TypeData.GetFullName(selectedType);
                        typeFullNameProperty.stringValue = fullName;
                        valueLabel.value = selectedType?.Name ?? "None";
                        typeFullNameProperty.serializedObject.ApplyModifiedProperties();
                        SetValueWithoutNotify(fullName);
                        this.GetFirstAncestorOfType<IBindingEditorContextProvider>()?.OnTypeDataChanged(selectedType);
                    });
                    select.Width = 200;
                    PopupWindow.Show(((VisualElement)evt.target).worldBound, select);
                });
            }

            private static VisualElement BuildInput(out TextField valueLabel, out Button button)
            {
                var input = new VisualElement
                {
                    style =
                    {
                        flexDirection = FlexDirection.Row,
                        alignItems = Align.Center,
                        flexGrow = 1,
                        flexShrink = 1,
                        marginLeft = 0,
                        marginRight = 0,
                        marginTop = 0,
                        marginBottom = 0,
                        paddingLeft = 0,
                        paddingRight = 0,
                        paddingTop = 0,
                        paddingBottom = 0,
                    }
                };

                valueLabel = new TextField
                {
                    style =
                    {
                        flexGrow = 1, flexShrink = 1, flexWrap = Wrap.Wrap,
                        marginLeft = 0, marginRight = 0, marginTop = 0, marginBottom = 0,
                    },
                    isReadOnly = true,
                };
                input.Add(valueLabel);

                button = new Button
                {
                    style =
                    {
                        width = 18, height = 18, flexShrink = 0,
                        marginLeft = 2, marginRight = 0, marginTop = 0, marginBottom = 0,
                        paddingLeft = 0, paddingRight = 0, paddingTop = 0, paddingBottom = 0,
                    },
                    text = "<"
                };
                input.Add(button);

                return input;
            }
        }
    }
}
