namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class
        UnityEngine_UIElements_AbstractProgressBarBag : Abg.Properties.PropertyBag<
            UnityEngine.UIElements.AbstractProgressBar>
    {
        public UnityEngine_UIElements_AbstractProgressBarBag() : base(Abg.Properties
            .PropertyBags<UnityEngine.UIElements.BindableElement>.GetInstance)
        {
            AddProperties(
                new Abg.Properties.DelegateProperty<UnityEngine.UIElements.AbstractProgressBar, string>("title",
                    (UnityEngine.UIElements.AbstractProgressBar container, out string value) => value = container.title,
                    (UnityEngine.UIElements.AbstractProgressBar container, in string value) => container.title = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UIElements.AbstractProgressBar, float>("lowValue",
                    (UnityEngine.UIElements.AbstractProgressBar container, out float value) =>
                        value = container.lowValue,
                    (UnityEngine.UIElements.AbstractProgressBar container, in float value) =>
                        container.lowValue = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UIElements.AbstractProgressBar, float>("highValue",
                    (UnityEngine.UIElements.AbstractProgressBar container, out float value) =>
                        value = container.highValue,
                    (UnityEngine.UIElements.AbstractProgressBar container, in float value) =>
                        container.highValue = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UIElements.AbstractProgressBar, float>("value",
                    (UnityEngine.UIElements.AbstractProgressBar container, out float value) => value = container.value,
                    (UnityEngine.UIElements.AbstractProgressBar container, in float value) => container.value = value)
            );
        }
    }
}