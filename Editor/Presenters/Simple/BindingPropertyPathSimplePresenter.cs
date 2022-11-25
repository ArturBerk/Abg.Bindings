using System;
using Abg.Bingings;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Abg.Bindings
{
    internal class BindingPropertyPathSimplePresenter
        : SubStructPresenter<BindingDefinition, BindingPropertyPath, BindingDefinitionSimplePresenter>
    {
        public string[] Elements
        {
            get => Model.Elements;
            set
            {
                Model.Elements = value;
                Invalidate("Update scene path");
                ElementsChanged?.Invoke(value);
            }
        }

        public event Action<string[]> ElementsChanged;

        public Component ContainerComponent => Parent.ContainerComponent;

        public BindingPropertyPathSimplePresenter(BindingDefinition parentModel, BindingPropertyPath model, 
            Action<BindingDefinition, BindingPropertyPath> modelSetter, BindingDefinitionSimplePresenter parent)
            : base(parentModel, model, modelSetter, parent)
        {
            if (Elements == null || Elements.Length == 0)
            {
                Elements = new [] { "self" };
            }
        }

        public void GotoElement(int index)
        {
            var containerComponent = ContainerComponent;
            if (containerComponent == null) return;
            var transform = containerComponent.transform;
            for (int i = 0; i < index + 1; i++)
            {
                var element = Model.Elements[i];
                if (element == "this") continue;
                transform = transform.Find(element);
                if (transform == null) return;
            }

            Selection.SetActiveObjectWithContext(transform.gameObject, containerComponent);
        }

        public bool TryGetTargetGameObject(out GameObject target)
        {
            return Parent.TryGetTargetGameObject(out target);
        }
        
        public bool TryGetTargetObject(out Object target)
        {
            return Parent.TryGetTargetObject(out target);
        }

        public bool IsValidTargetObject(Object obj)
        {
            return Parent.IsValidTargetObject(obj);
        }

        public void SetTargetObject(Object obj)
        {
            Parent.SetTargetObject(obj);
        }
    }
}