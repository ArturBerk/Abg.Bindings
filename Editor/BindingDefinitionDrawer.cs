using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [CustomPropertyDrawer(typeof(BindingDefinition))]
    internal class BindingDefinitionDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var sb = new StringBuilder();
            var targetProperty = property.FindPropertyRelative("Target");
            var destPathProperty = property.FindPropertyRelative("DestPropertyPath").FindPropertyRelative("Elements");
            var directionProperty = property.FindPropertyRelative("Direction");
            var sourcePathProperty =
                property.FindPropertyRelative("SourcePropertyPath").FindPropertyRelative("Elements");
            var oneTimeProperty = property.FindPropertyRelative("OneTime");

            sb.Append('[');
            sb.Append(targetProperty.objectReferenceValue?.name);
            sb.Append(']');
            for (int i = 0; i < destPathProperty.arraySize; i++)
            {
                sb.Append('.');
                sb.Append(destPathProperty.GetArrayElementAtIndex(i).stringValue);
            }

            var oneTime = oneTimeProperty.boolValue;

            if (oneTime)
            {
                sb.Append(" = ");
            }
            else
            {
                var direction = (BindingDirection)directionProperty.enumValueFlag;
                switch (direction)
                {
                    case BindingDirection.ToDestination:
                        sb.Append(" <= ");
                        break;
                    case BindingDirection.ToSource:
                        sb.Append(" => ");
                        break;
                    case BindingDirection.TwoWay:
                        sb.Append(" <=> ");
                        break;
                }
            }

            //sb.Append("[DataContext]");
            for (int i = 0; i < sourcePathProperty.arraySize; i++)
            {
                if (i > 0)
                    sb.Append('.');
                sb.Append(sourcePathProperty.GetArrayElementAtIndex(i).stringValue);
            }

            GUI.Label(position, sb.ToString());
        }

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            // var root = Assets.DefinitionDrawerTemplate.Instantiate();
            // root.styleSheets.Add(Assets.ContainerStylesTemplate);
            // root.style.flexDirection = FlexDirection.Row;
            //
            // var targetProperty = property.FindPropertyRelative(nameof(BindingDefinition.Target));
            // var destPathProperty = property.FindPropertyRelative(nameof(BindingDefinition.DestPropertyPath));
            // var directionProperty = property.FindPropertyRelative(nameof(BindingDefinition.Direction));
            // var sourcePathProperty = property.FindPropertyRelative(nameof(BindingDefinition.SourcePropertyPath));
            // var oneTimeProperty = property.FindPropertyRelative(nameof(BindingDefinition.OneTime));
            //
            // var destField = root.Q<BindingPropertyPathField>("DestPropertyPathField");
            // destField.ContainerTypeProvider = new TargetContainerTypeProvider(targetProperty);
            // destField.SetSerializedProperty(destPathProperty);
            //
            // var sourceField = root.Q<BindingPropertyPathField>("SourcePropertyPathField");
            // sourceField.ContainerTypeProvider = new DataContextTypeProvider(root);
            // sourceField.SetSerializedProperty(sourcePathProperty);
            //
            // var targetField = root.Q<BindingTargetField>("TargetField");
            // targetField.SetSerializedProperty(targetProperty);
            //
            // var directionField = root.Q<BindingDirectionField>("DirectionField");
            // directionField.SetSerializedProperties(directionProperty, oneTimeProperty);
            
            return new BindingDefinitionField(property);
        }
    }
}