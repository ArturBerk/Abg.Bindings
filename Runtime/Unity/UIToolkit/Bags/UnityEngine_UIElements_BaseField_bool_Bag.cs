using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_BaseField_bool_Bag : PropertyBag<UnityEngine.UIElements.BaseField<bool>>
    {
        public UnityEngine_UIElements_BaseField_bool_Bag() : base(PropertyBags<UnityEngine.UIElements.BindableElement>
            .GetInstance)
        {
            AddProperties(
                new DelegateProperty<UnityEngine.UIElements.BaseField<bool>, bool>("value",
                    (UnityEngine.UIElements.BaseField<bool> container, out bool value) => value = container.value,
                    (UnityEngine.UIElements.BaseField<bool> container, in bool value) => container.value = value
                ),
                new DelegateProperty<UnityEngine.UIElements.BaseField<bool>, UnityEngine.UIElements.Label>(
                    "labelElement",
                    (UnityEngine.UIElements.BaseField<bool> container, out UnityEngine.UIElements.Label value) =>
                        value = container.labelElement,
                    null
                ),
                new DelegateProperty<UnityEngine.UIElements.BaseField<bool>, string>("label",
                    (UnityEngine.UIElements.BaseField<bool> container, out string value) => value = container.label,
                    (UnityEngine.UIElements.BaseField<bool> container, in string value) => container.label = value
                ),
                new DelegateProperty<UnityEngine.UIElements.BaseField<bool>, bool>("showMixedValue",
                    (UnityEngine.UIElements.BaseField<bool> container, out bool value) =>
                        value = container.showMixedValue,
                    (UnityEngine.UIElements.BaseField<bool> container, in bool value) =>
                        container.showMixedValue = value
                )
            );
        }
    }
}