using System.Collections.Generic;
using Abg.Properties;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class TMPro_TextMeshProUGUIProperties
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<TextMeshProUGUI>.Instance.AddProperties(
                new SelfProperty<TextMeshProUGUI>(),
                new DelegateProperty<TextMeshProUGUI, string>("text",
                    (TextMeshProUGUI container, out string value) => value = container.text,
                    (TextMeshProUGUI container, in string value) => container.text = value)
            );
            DefaultBindings.AddProvider(new TextMeshProUGUIDefaultBindingsProvider());
        }

        private class TextMeshProUGUIDefaultBindingsProvider : IDefaultBindingsProvider
        {
            public IEnumerable<BindingDefinition> Apply(GameObject targetObject)
            {
                if (!targetObject.TryGetComponent<TextMeshProUGUI>(out var textMeshProUGUI)) yield break;
                yield return new BindingDefinition
                {
                    Direction = BindingDirection.ToDestination,
                    Target = textMeshProUGUI,
                    DestPropertyPath = new BindingPropertyPath { Elements = new[] { "text" } },
                    OneTime = false
                };
            }
        }
    }
}