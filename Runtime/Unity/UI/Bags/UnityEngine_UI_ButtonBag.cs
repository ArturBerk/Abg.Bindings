using System.Collections.Generic;
using Abg.Properties;
using UnityEngine;
using UnityEngine.UI;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UI_ButtonBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Button>.Instance.AddProperties(
                new ButtonCommandProperty("command")
            );
            DefaultBindings.AddProvider(new ButtonDefaultBindingsProvider());
        }

        private class ButtonDefaultBindingsProvider : IDefaultBindingsProvider
        {
            public IEnumerable<BindingDefinition> Apply(GameObject targetObject)
            {
                if (!targetObject.TryGetComponent<Button>(out var button)) yield break;
                yield return new BindingDefinition
                {
                    Direction = BindingDirection.ToDestination,
                    Target = button,
                    DestPropertyPath = new BindingPropertyPath { Elements = new[] { "command" } },
                    OneTime = true
                };
            }
        }
    }
}