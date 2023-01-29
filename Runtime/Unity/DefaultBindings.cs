using System.Collections.Generic;
using UnityEngine;

namespace Abg.Bindings
{
    public static class DefaultBindings
    {
        private static readonly List<IDefaultBindingsProvider> defaultBindingsProviders =
            new List<IDefaultBindingsProvider>();

        public static void AddProvider(IDefaultBindingsProvider provider)
        {
            lock (defaultBindingsProviders)
            {
                defaultBindingsProviders.Add(provider);
            }
        }

        internal static BindingContainer Apply(BindingContainer container, GameObject targetObject)
        {
            BindingDefinition[] bindingDefinitions = null;
            foreach (IDefaultBindingsProvider bindingsProvider in defaultBindingsProviders)
            {
                foreach (BindingDefinition bindingDefinition in bindingsProvider.Apply(targetObject))
                {
                    if (container == null)
                    {
                        container = new BindingContainer();
                        bindingDefinitions = container.BindingDefinitions;
                    }

                    Arrays.Add(ref bindingDefinitions, bindingDefinition);
                }
            }

            if (bindingDefinitions != null)
            {
                container.BindingDefinitions = bindingDefinitions;
            }

            return container;
        }
    }

    public interface IDefaultBindingsProvider
    {
        public IEnumerable<BindingDefinition> Apply(GameObject targetObject);
    }
}