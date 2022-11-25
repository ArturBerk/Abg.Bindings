namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class
        UnityEngine_UIElements_TextElementBag : Abg.Properties.PropertyBag<UnityEngine.UIElements.TextElement>
    {
        public UnityEngine_UIElements_TextElementBag() : base(Abg.Properties
            .PropertyBags<UnityEngine.UIElements.BindableElement>.GetInstance)
        {
            AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UIElements.TextElement>(),
                new Abg.Properties.DelegateProperty<UnityEngine.UIElements.TextElement, System.String>("text",
                    (UnityEngine.UIElements.TextElement container, out System.String value) => value = container.text,
                    (UnityEngine.UIElements.TextElement container, in System.String value) => container.text = value
                )
            );
        }
    }
}