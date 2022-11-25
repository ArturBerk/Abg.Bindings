using System;
using Abg.Bingings;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Abg.Bindings
{
    internal class BindingTargetPresenter
        : SubPresenter<BindingDefinition, BindingDefinitionSimplePresenter>
    {
        public Object Target
        {
            get => Model.Target;
            set
            {
                Model.Target = value;
                Invalidate("Change component type");
                ComponentChanged?.Invoke(Target);
            }
        }

        public event Action<Object> ComponentChanged;

        public Component ContainerComponent => Parent.ContainerComponent;

        public bool TryGetTargetGameObject(out GameObject target)
        {
            return Parent.TryGetTargetGameObject(out target);
        }
        
        public void SetTargetObject(Object component)
        {
            Parent.SetTargetObject(component);
            Target = component;
        }

        public bool IsValidTargetObject(Object component)
        {
            return Parent.IsValidTargetObject(component);
        }

        public BindingTargetPresenter(BindingDefinition parentModel, BindingDefinitionSimplePresenter parent)
            : base(parentModel, parent)
        {
        }
    }
}