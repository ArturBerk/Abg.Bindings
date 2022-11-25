using System;
using Abg.Bingings;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Abg.Bindings
{
    internal interface IBindingDefinitionPresenter
    {
        BindingDirection Direction { get; set; }
        bool OneTime { get; set; }
        void Invalidate(string message);
    }
    
    internal class BindingDefinitionSimplePresenter :
        SubPresenter<BindingDefinition, BindingContainerSimplePresenter>, IBindingDefinitionPresenter
    {
        public readonly BindingTargetPresenter Target;
        public readonly BindingPropertyPathSimplePresenter SourcePropertyPath;
        public readonly BindingPropertyPathSimplePresenter DestPropertyPath;
        private bool isActive;
        public Component ContainerComponent => Parent.ContainerComponent;

        public BindingDirection Direction
        {
            get => Model.Direction;
            set => Model.Direction = value;
        }

        public bool OneTime
        {
            get => Model.OneTime;
            set => Model.OneTime = value;
        }

        public bool IsActive
        {
            get => isActive;
            set
            {
                if (isActive == value) return;
                isActive = value;
                IsActiveChanged?.Invoke(isActive);

                if (isActive) Parent.SetActive(this);
            }
        }

        public event Action<bool> IsActiveChanged;

        public BindingDefinitionSimplePresenter(BindingDefinition model, BindingContainerSimplePresenter parent)
            : base(model, parent)
        {
            if (model.Direction == 0) model.Direction = BindingDirection.ToDestination;

            Target = new BindingTargetPresenter(model, this);

            SourcePropertyPath =
                new BindingPropertyPathSimplePresenter(model, model.SourcePropertyPath,
                    (m, s) => m.SourcePropertyPath = s, this);

            DestPropertyPath =
                new BindingPropertyPathSimplePresenter(model, model.DestPropertyPath,
                    (m, s) => m.DestPropertyPath = s, this);
        }

        public bool TryGetTargetGameObject(out GameObject target)
        {
            target = null;
            if (Target.Target != null)
            {
                switch (Target.Target)
                {
                    case GameObject go:
                        target = go;
                        return true;
                    case Component c:
                        target = c.gameObject;
                        return true;
                    default:
                        return false;
                }
            }

            var containerComponent = ContainerComponent;
            if (containerComponent == null) return false;
            target = containerComponent.gameObject;
            return true;
        }

        public bool IsValidTargetObject(Object obj)
        {
            return true;
        }

        public void SetTargetObject(Object obj)
        {
            if (!IsValidTargetObject(obj)) return;

            Target.Target = obj;
        }

        public bool TryGetTargetObject(out Object target)
        {
            target = Target.Target;
            return target != null;
        }
        
        public Type GetDataContextType()
        {
            return Parent.DataContextType;
        }
    }
}