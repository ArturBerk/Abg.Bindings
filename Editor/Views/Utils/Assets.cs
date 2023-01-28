using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class Assets
    {
        private const string uiPath = "Abg.Bindings/Ui/";
        private const string targetView = uiPath + "Target";
        private const string definitionDrawerView = uiPath + "DefinitionDrawer";
        private const string directionView = uiPath + "Direction";
        private const string propertyPathView = uiPath + "PropertyPath";
        private const string bindingDrawerStyles = uiPath + "BindingDrawerStyles";

        public static VisualTreeAsset TargetTemplate => Resources.Load<VisualTreeAsset>(targetView);
        public static VisualTreeAsset DefinitionDrawerTemplate => Resources.Load<VisualTreeAsset>(definitionDrawerView);
        public static VisualTreeAsset DirectionTemplate => Resources.Load<VisualTreeAsset>(directionView);
        public static VisualTreeAsset PropertyPathTemplate => Resources.Load<VisualTreeAsset>(propertyPathView);
        public static StyleSheet BindingDrawerStyles => Resources.Load<StyleSheet>(bindingDrawerStyles);
    }
}