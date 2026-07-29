using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal class BindingDefinitionField : VisualElement
    {
        public BindingDefinitionField(SerializedProperty property)
        {
            Assets.DefinitionDrawerTemplate.CloneTree(this);
            this.styleSheets.Add(Assets.BindingDrawerStyles);

            var targetProperty = property.FindPropertyRelative(nameof(BindingDefinition.Target));
            var destPathProperty = property.FindPropertyRelative(nameof(BindingDefinition.DestPropertyPath));
            var directionProperty = property.FindPropertyRelative(nameof(BindingDefinition.Direction));
            var sourcePathProperty = property.FindPropertyRelative(nameof(BindingDefinition.SourcePropertyPath));
            var oneTimeProperty = property.FindPropertyRelative(nameof(BindingDefinition.OneTime));
            
            var destField = this.Q<BindingPropertyPathField>("DestPropertyPathField");
            destField.ContainerTypeProvider = new TargetContainerTypeProvider(targetProperty);
            destField.SetSerializedProperty(destPathProperty);

            var sourceField = this.Q<BindingPropertyPathField>("SourcePropertyPathField");
            sourceField.ContainerTypeProvider = new DataContextTypeProvider(this);
            sourceField.SetSerializedProperty(sourcePathProperty);

            var targetField = this.Q<BindingTargetField>("TargetField");
            targetField.SetSerializedProperty(targetProperty);

            var directionField = this.Q<BindingDirectionField>("DirectionField");
            directionField.SetSerializedProperties(directionProperty, oneTimeProperty);

            var converterProperty = property.FindPropertyRelative(nameof(BindingDefinition.Converter));
            var converterField = this.Q<BindingConverterField>("ConverterField");
            this.Q("ConverterEditorContainer").Add(converterField.EditorContainer);
            converterField.SetSerializedProperty(converterProperty,
                () => ConverterTypeResolver.ResolveValueType(sourceField.ContainerTypeProvider, sourceField.Elements),
                () => ConverterTypeResolver.ResolveValueType(destField.ContainerTypeProvider, destField.Elements));
        }

        private class DataContextTypeProvider : IContainerTypeProvider
        {
            private readonly VisualElement ve;

            public DataContextTypeProvider(VisualElement ve)
            {
                this.ve = ve;
            }

            public Type GetContainerType()
            {
                if (!ve.TryGetAncestor(out IBindingEditorContextProvider editor)) return null;
                return editor.DataContextType;
            }
        }

        private class TargetContainerTypeProvider : IContainerTypeProvider
        {
            private SerializedProperty targetObjectSerializedProperty;

            public TargetContainerTypeProvider(SerializedProperty targetObjectSerializedProperty)
            {
                this.targetObjectSerializedProperty = targetObjectSerializedProperty;
            }

            public Type GetContainerType()
            {
                return targetObjectSerializedProperty.objectReferenceValue?.GetType();
            }
        }
    }
}