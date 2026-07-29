using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UxmlElement]
    internal partial class BindingConverterField : VisualElement
    {
        private readonly Button toggleButton;
        private readonly VisualElement editorContainer;
        private readonly Button typeButton;
        private readonly VisualElement fieldsContainer;

        private SerializedProperty converterProperty;
        private Func<Type> sourceValueTypeProvider;
        private Func<Type> destinationValueTypeProvider;
        private bool expanded;

        /// <summary>
        /// Редактор конвертера. Может быть перенесён в другой контейнер, чтобы
        /// отображаться отдельной строкой под редактором BindingDefinition.
        /// </summary>
        public VisualElement EditorContainer => editorContainer;

        public BindingConverterField()
        {
            toggleButton = new Button(OnToggleClicked) { text = "C", tooltip = "Converter" };
            toggleButton.AddToClassList("ConverterToggle");
            Add(toggleButton);

            editorContainer = new VisualElement();
            editorContainer.AddToClassList("ConverterEditor");
            Add(editorContainer);

            typeButton = new Button(OnTypeButtonClicked);
            typeButton.AddToClassList("ConverterType");
            editorContainer.Add(typeButton);

            fieldsContainer = new VisualElement();
            fieldsContainer.AddToClassList("ConverterFields");
            editorContainer.Add(fieldsContainer);
        }

        public void SetSerializedProperty(SerializedProperty converterProperty,
            Func<Type> sourceValueTypeProvider, Func<Type> destinationValueTypeProvider)
        {
            this.converterProperty = converterProperty;
            this.sourceValueTypeProvider = sourceValueTypeProvider;
            this.destinationValueTypeProvider = destinationValueTypeProvider;

            expanded = converterProperty.managedReferenceValue != null;
            UpdateView();
        }

        private void OnToggleClicked()
        {
            expanded = !expanded;
            if (!expanded) SetConverterType(null);
            UpdateView();
        }

        private void OnTypeButtonClicked()
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("None"), converterProperty.managedReferenceValue == null,
                () => SetConverterType(null));

            var types = ConverterTypeResolver.GetConverterTypes(
                sourceValueTypeProvider?.Invoke(), destinationValueTypeProvider?.Invoke());

            foreach (var type in types)
            {
                var captured = type;
                menu.AddItem(new GUIContent(captured.Name),
                    converterProperty.managedReferenceValue?.GetType() == captured,
                    () => SetConverterType(captured));
            }

            menu.ShowAsContext();
        }

        private void SetConverterType(Type type)
        {
            converterProperty.managedReferenceValue = type == null ? null : Activator.CreateInstance(type);
            converterProperty.serializedObject.ApplyModifiedProperties();
            converterProperty.serializedObject.Update();
            UpdateView();
        }

        private void UpdateView()
        {
            editorContainer.style.display = expanded ? DisplayStyle.Flex : DisplayStyle.None;
            toggleButton.EnableInClassList("ConverterToggleActive",
                converterProperty != null && converterProperty.managedReferenceValue != null);

            var value = converterProperty?.managedReferenceValue;
            typeButton.text = value == null ? "None" : value.GetType().Name;
            RebuildFields();
        }

        /// <summary>
        /// Рисует поля конвертера напрямую, без внешнего foldout,
        /// который PropertyField создаёт для [SerializeReference].
        /// </summary>
        private void RebuildFields()
        {
            fieldsContainer.Clear();

            if (converterProperty == null || converterProperty.managedReferenceValue == null)
            {
                fieldsContainer.style.display = DisplayStyle.None;
                return;
            }

            var iterator = converterProperty.Copy();
            var end = converterProperty.GetEndProperty();
            var hasFields = false;
            var enterChildren = true;
            while (iterator.NextVisible(enterChildren) && !SerializedProperty.EqualContents(iterator, end))
            {
                enterChildren = false;
                var field = new PropertyField(iterator.Copy());
                field.BindProperty(iterator.Copy());
                fieldsContainer.Add(field);
                hasFields = true;
            }

            fieldsContainer.style.display = hasFields ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
