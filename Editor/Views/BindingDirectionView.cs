using System;
using Abg.Bingings;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal class BindingDirectionView : View<IBindingDefinitionPresenter>
    {
        public new class UxmlFactory : UxmlFactory<BindingDirectionView> {}

        private readonly Button changeDirectionButton;

        private readonly VisualElement oneTime;
        private readonly VisualElement toSource;
        private readonly VisualElement toDestination;
        private readonly VisualElement twoWay;

        public BindingDirectionView()
        {
            Assets.DirectionTemplate.CloneTree(this);
            changeDirectionButton = this.Q<Button>();
            changeDirectionButton.clickable = new Clickable(OnChangeDirectionClicked);

            oneTime = this.Q<VisualElement>("OneTime");
            toSource = this.Q<VisualElement>("ToSource");
            toDestination = this.Q<VisualElement>("ToDestination");
            twoWay = this.Q<VisualElement>("TwoWay");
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
            switch (Presenter.Direction)
            {
                case BindingDirection.ToDestination:
                    if (Presenter.OneTime)
                    {
                        Presenter.Direction = BindingDirection.ToDestination;
                        Presenter.OneTime = false;
                    }
                    else
                    {
                        Presenter.Direction = BindingDirection.ToSource;
                        Presenter.OneTime = false;
                    }
                    break;
                case BindingDirection.ToSource:
                    Presenter.Direction = BindingDirection.TwoWay;
                    Presenter.OneTime = false;
                    break;
                case BindingDirection.TwoWay:
                    Presenter.Direction = BindingDirection.ToDestination;
                    Presenter.OneTime = true;
                    break;
            }

            UpdateIndicator();
            Presenter.Invalidate("Binding direction changed");
        }

        private void UpdateIndicator()
        {
            switch (Presenter.Direction)
            {
                case BindingDirection.ToDestination:
                    ActivateIndicator(Presenter.OneTime ? oneTime : toDestination);
                    changeDirectionButton.tooltip = Presenter.OneTime ? "One Time" : "To Destination";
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

        protected override void OnPresenterAttached(IBindingDefinitionPresenter presenter)
        {
            UpdateIndicator();
        }
    }
}