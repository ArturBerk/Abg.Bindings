namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class
        UnityEngine_UIElements_BaseBoolFieldBag : Abg.Properties.PropertyBag<UnityEngine.UIElements.BaseBoolField>
    {
        public UnityEngine_UIElements_BaseBoolFieldBag() : base(Abg.Properties
            .PropertyBags<UnityEngine.UIElements.BaseField<bool>>.GetInstance)
        {
            AddProperties(
                new Abg.Properties.DelegateProperty<UnityEngine.UIElements.BaseBoolField, string>("text",
                    (UnityEngine.UIElements.BaseBoolField container, out string value) => value = container.text,
                    (UnityEngine.UIElements.BaseBoolField container, in string value) => container.text = value
                )
            );
        }
    }
}