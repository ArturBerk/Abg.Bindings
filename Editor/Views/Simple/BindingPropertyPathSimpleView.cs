using System;
using System.Collections.Generic;
using System.Linq;
using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal interface IContainerTypeProvider
    {
        Type GetContainerType();
    }
    
    internal class BindingPropertyPathSimpleView : View<BindingPropertyPathSimplePresenter>
    {
        public new class UxmlFactory : UxmlFactory<BindingPropertyPathSimpleView>
        {
            private readonly UxmlBoolAttributeDescription leftConnectorEnabled =
                new UxmlBoolAttributeDescription { name = "leftConnector", defaultValue = true };
    
            private readonly UxmlBoolAttributeDescription rightConnectorEnabled =
                new UxmlBoolAttributeDescription { name = "rightConnector", defaultValue = true };
    
            public override IEnumerable<UxmlAttributeDescription> uxmlAttributesDescription
            {
                get
                {
                    yield return leftConnectorEnabled;
                    yield return rightConnectorEnabled;
                }
            }
    
            public override VisualElement Create(IUxmlAttributes bag, CreationContext cc)
            {
                var visualElement = (BindingPropertyPathSimpleView)base.Create(bag, cc);
                visualElement.IsLeftConnectorEnabled = leftConnectorEnabled.GetValueFromBag(bag, cc);
                visualElement.IsRightConnectorEnabled = rightConnectorEnabled.GetValueFromBag(bag, cc);
                return visualElement;
            }
        }
    
        private readonly VisualElement container;
    
        public bool IsLeftConnectorEnabled
        {
            set { this.Q<VisualElement>("ConnectorLeft").visible = value; }
        }
    
        public bool IsRightConnectorEnabled
        {
            set { this.Q<VisualElement>("ConnectorRight").visible = value; }
        }
    
        private IContainerTypeProvider containerTypeProvider;
    
        public IContainerTypeProvider ContainerTypeProvider
        {
            get => containerTypeProvider;
            set => containerTypeProvider = value;
        }
    
        public BindingPropertyPathSimpleView()
        {
            this.AddToClassList("BackBox");
            Assets.PropertyPathTemplate.CloneTree(this);
            container = this.Q<VisualElement>("Container");
    
            this.AddManipulator(new TextEditManipulator(
                new ManipulatorActivationFilter { button = 0, clickCount = 2 },
                () => string.Join(".", Presenter.Elements), SetElementsText)
            );
        }
    
        private void SetElementsText(string elementsText)
        {
            Presenter.Elements = elementsText
                .Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToArray();
        }
    
        protected override void OnPresenterDetached(BindingPropertyPathSimplePresenter presenter)
        {
            presenter.ElementsChanged -= PresenterOnElementsChanged;
        }
    
        protected override void OnPresenterAttached(BindingPropertyPathSimplePresenter presenter)
        {
            presenter.ElementsChanged += PresenterOnElementsChanged;
            PresenterOnElementsChanged(presenter.Elements);
        }
    
        private void PresenterOnElementsChanged(string[] elements)
        {
            container.Clear();
            if (elements != null)
            {
                for (var index = 0; index < elements.Length; index++)
                {
                    var element = elements[index];
                    var pathElement = new PathElement();
                    pathElement.SetValue(element, index);
                    container.Add(pathElement);
                    if (index < elements.Length - 1)
                    {
                        var separator = new Label(".");
                        separator.AddToClassList("PathSeparator");
                        container.Add(separator);
                    }
    
                    pathElement.AddManipulator(new ContextMenuManipulator<PathElement>(
                        (element1, menu) => BuildContextMenuForIndex(menu, element1.Index)));
                }
            }
        }
    
        private void BuildContextMenuForIndex(DropdownMenu menu, int selectedElementIndex)
        {
            var containerType = containerTypeProvider?.GetContainerType();
            if (containerType == null) return;
    
            var elementIndex = selectedElementIndex;
            var propertyBag = PropertyBags.InstanceForContainer(containerType);
            while (elementIndex > 0)
            {
                var element = Presenter.Elements[selectedElementIndex - elementIndex];
                if (!propertyBag.TryGetProperty(element, out var property)) return;
                containerType = property.ValueType;
                propertyBag = PropertyBags.InstanceForContainer(containerType);
                --elementIndex;
            }
    
            foreach (var property in propertyBag.AllProperties)
            {
                var propertyName = property.Path.ToString();
                var propertyMenuPath = property.ContainerType == containerType 
                    ? propertyName
                    : property.ContainerType.Name + "/" + propertyName;
                menu.AppendAction(propertyMenuPath,
                    OnContextMenuAction,
                    arg => DropdownMenuAction.Status.Normal,
                    (propertyName, selectedElementIndex));
            }
        }
    
        private void OnContextMenuAction(DropdownMenuAction action)
        {
            var path = ((string, int))action.userData;
            var elements = Presenter.Elements;
            Array.Resize(ref elements, path.Item2 + 1);
            elements[elements.Length - 1] = path.Item1;
    
            PresenterOnElementsChanged(Presenter.Elements);
            Presenter.Invalidate("Property Path changed");
        }
    }
}