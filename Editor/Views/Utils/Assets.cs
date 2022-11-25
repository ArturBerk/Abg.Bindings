using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class Assets
    {
        private const string uiPath = "Abg.Bindings/Ui/";
        private const string containerView = uiPath + "Container";
        private const string componentView = uiPath + "Component";
        private const string targetView = uiPath + "Target";
        private const string definitionView = uiPath + "Definition";
        private const string definitionSimpleView = uiPath + "DefinitionSimple";
        private const string directionView = uiPath + "Direction";
        private const string propertyPathView = uiPath + "PropertyPath";
        private const string scenePathView = uiPath + "ScenePath";
        private const string containerStyles = uiPath + "BindingContainerStyles";

        public static VisualTreeAsset ContainerTemplate => Resources.Load<VisualTreeAsset>(containerView);
        public static VisualTreeAsset ComponentTemplate => Resources.Load<VisualTreeAsset>(componentView);
        public static VisualTreeAsset TargetTemplate => Resources.Load<VisualTreeAsset>(targetView);
        public static VisualTreeAsset DefinitionTemplate => Resources.Load<VisualTreeAsset>(definitionView);
        public static VisualTreeAsset DefinitionSimpleTemplate => Resources.Load<VisualTreeAsset>(definitionSimpleView);
        public static VisualTreeAsset DirectionTemplate => Resources.Load<VisualTreeAsset>(directionView);
        public static VisualTreeAsset PropertyPathTemplate => Resources.Load<VisualTreeAsset>(propertyPathView);
        public static VisualTreeAsset ScenePathTemplate => Resources.Load<VisualTreeAsset>(scenePathView);
        public static StyleSheet ContainerStylesTemplate => Resources.Load<StyleSheet>(containerStyles);
    }
}