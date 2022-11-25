using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Abg.Bindings
{
    internal class BindingContainerSimplePresenter : RootPresenter<BindingContainer>
    {
        private readonly IDataContextTypeProvider dataContextTypeProvider;
        private List<BindingDefinitionSimplePresenter> definitions;

        public bool IsContainerInGameObject => Container is Component;
        public Component ContainerComponent => (Component)Container;

        public BindingContainerSimplePresenter(BindingContainer model, Object target, IDataContextTypeProvider dataContextTypeProvider) : base(model, target)
        {
            this.dataContextTypeProvider = dataContextTypeProvider;
            definitions = model.BindingDefinitions
                .Select(bd => new BindingDefinitionSimplePresenter(bd, this))
                .ToList();
        }

        public IReadOnlyList<BindingDefinitionSimplePresenter> Definitions => definitions;

        public Type DataContextType => dataContextTypeProvider.DataContextType;

        public void Add(BindingDefinition definition)
        {
            Model.BindingDefinitions = Model.BindingDefinitions.Add(definition);
            definitions.Add(new BindingDefinitionSimplePresenter(definition, this));
            Invalidate("Add binding definition");
        }

        public void RemoveActive()
        {
            for (var index = 0; index < definitions.Count; index++)
            {
                var bindingDefinitionPresenter = definitions[index];
                if (bindingDefinitionPresenter.IsActive)
                {
                    definitions.RemoveAt(index);
                    Model.BindingDefinitions = Model.BindingDefinitions.RemoveAt(index);
                    Invalidate("Binding definition removed");
                    return;
                }
            }
        }

        public void SetActive(BindingDefinitionSimplePresenter bindingDefinitionPresenter)
        {
            foreach (var definitionPresenter in definitions)
            {
                definitionPresenter.IsActive = ReferenceEquals(definitionPresenter, bindingDefinitionPresenter);
            }
        }
    }
}