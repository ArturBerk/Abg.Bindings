using UnityEditor;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal class BindingDirectionField : VisualElement
    {
        public new class UxmlFactory : UxmlFactory<BindingDirectionField> {}

        private SerializedProperty directionProperty;
        private SerializedProperty oneTimeProperty;
        private readonly Button changeDirectionButton;

        private readonly VisualElement oneTime;
        private readonly VisualElement toSource;
        private readonly VisualElement toDestination;
        private readonly VisualElement twoWay;

        private BindingDirection Direction
        {
            get => (BindingDirection)directionProperty.enumValueFlag;
            set => directionProperty.enumValueFlag = (int)value;
        }

        private bool OneTime
        {
            get => oneTimeProperty.boolValue;
            set => oneTimeProperty.boolValue = value;
        }

        public BindingDirectionField()
        {
            Assets.DirectionTemplate.CloneTree(this);
            changeDirectionButton = this.Q<Button>();
            changeDirectionButton.clickable = new Clickable(OnChangeDirectionClicked);

            oneTime = this.Q<VisualElement>("OneTime");
            toSource = this.Q<VisualElement>("ToSource");
            toDestination = this.Q<VisualElement>("ToDestination");
            twoWay = this.Q<VisualElement>("TwoWay");
        }

        public void SetSerializedProperties(SerializedProperty directionProperty, SerializedProperty oneTimeProperty)
        {
            this.directionProperty = directionProperty;
            this.oneTimeProperty = oneTimeProperty;
            if (Direction == BindingDirection.None)
            {
                Direction = BindingDirection.ToDestination;
                OneTime = false;
                directionProperty.serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }
            UpdateIndicator();
        }

        private void ActivateIndicator(VisualElement visualElement)
        {
            oneTime.style.display = ReferenceEquals(visualElement, oneTime) 
                ? DisplayStyle.Flex : DisplayStyle.None;
            toSource.style.display = ReferenceEquals(visualElement, toSource) 
                ? DisplayStyle.Flex : DisplayStyle.None;
            toDestination.style.display = ReferenceEquals(visualElement, toDestination) 
                ? DisplayStyle.Flex : DisplayStyle.None;
            twoWay.style.display = ReferenceEquals(visualElement, twoWay) 
                ? DisplayStyle.Flex : DisplayStyle.None;
        }
        
        private void OnChangeDirectionClicked()
        {
            switch (Direction)
            {
                case BindingDirection.ToDestination:
                    if (OneTime)
                    {
                        Direction = BindingDirection.ToDestination;
                        OneTime = false;
                    }
                    else
                    {
                        Direction = BindingDirection.ToSource;
                        OneTime = false;
                    }
                    break;
                case BindingDirection.ToSource:
                    Direction = BindingDirection.TwoWay;
                    OneTime = false;
                    break;
                case BindingDirection.TwoWay:
                    Direction = BindingDirection.ToDestination;
                    OneTime = true;
                    break;
                default:
                    Direction = BindingDirection.ToDestination;
                    OneTime = false;
                    break;
            }
           
            directionProperty.serializedObject.ApplyModifiedProperties();
            UpdateIndicator();
        }

        private void UpdateIndicator()
        {
            switch (Direction)
            {
                case BindingDirection.ToDestination:
                    ActivateIndicator(OneTime ? oneTime : toDestination);
                    changeDirectionButton.tooltip = OneTime ? "One Time" : "To Destination";
                    //changeDirectionButton.text = Presenter.OneTime ? "=" : "<=";
                    break;
                case BindingDirection.ToSource:
                    ActivateIndicator(toSource);
                    changeDirectionButton.tooltip = "To Source";
                    //changeDirectionButton.text = "=>";
                    break;
                case BindingDirection.TwoWay:
                    ActivateIndicator(twoWay);
                    changeDirectionButton.tooltip = "Two Way";
                    //changeDirectionButton.text = "<=>";
                    break;
            }
        }
    }
}