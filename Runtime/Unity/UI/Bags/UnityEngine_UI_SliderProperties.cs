namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UI_SliderProperties
    {
        public static void ExposeStandardProperties()
        {
            var propertyBag = Abg.Properties.PropertyBags<UnityEngine.UI.Slider>.Instance;
            propertyBag.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UI.Slider>(),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,UnityEngine.RectTransform>("fillRect",
                    (UnityEngine.UI.Slider container, out UnityEngine.RectTransform value) => value = container.fillRect,
                    (UnityEngine.UI.Slider container, in UnityEngine.RectTransform value) => container.fillRect = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,UnityEngine.RectTransform>("handleRect",
                    (UnityEngine.UI.Slider container, out UnityEngine.RectTransform value) => value = container.handleRect,
                    (UnityEngine.UI.Slider container, in UnityEngine.RectTransform value) => container.handleRect = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,UnityEngine.UI.Slider.Direction>("direction",
                    (UnityEngine.UI.Slider container, out UnityEngine.UI.Slider.Direction value) => value = container.direction,
                    (UnityEngine.UI.Slider container, in UnityEngine.UI.Slider.Direction value) => container.direction = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,float>("minValue",
                    (UnityEngine.UI.Slider container, out float value) => value = container.minValue,
                    (UnityEngine.UI.Slider container, in float value) => container.minValue = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,float>("maxValue",
                    (UnityEngine.UI.Slider container, out float value) => value = container.maxValue,
                    (UnityEngine.UI.Slider container, in float value) => container.maxValue = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,bool>("wholeNumbers",
                    (UnityEngine.UI.Slider container, out bool value) => value = container.wholeNumbers,
                    (UnityEngine.UI.Slider container, in bool value) => container.wholeNumbers = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,float>("value",
                    (UnityEngine.UI.Slider container, out float value) => value = container.value,
                    (UnityEngine.UI.Slider container, in float value) => container.value = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,float>("normalizedValue",
                    (UnityEngine.UI.Slider container, out float value) => value = container.normalizedValue,
                    (UnityEngine.UI.Slider container, in float value) => container.normalizedValue = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Slider,UnityEngine.UI.Slider.SliderEvent>("onValueChanged",
                    (UnityEngine.UI.Slider container, out UnityEngine.UI.Slider.SliderEvent value) => value = container.onValueChanged,
                    (UnityEngine.UI.Slider container, in UnityEngine.UI.Slider.SliderEvent value) => container.onValueChanged = value)
            );
        }
    }
}