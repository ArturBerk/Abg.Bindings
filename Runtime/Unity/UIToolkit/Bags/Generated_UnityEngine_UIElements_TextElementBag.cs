using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_TextElementBag : PropertyBag<UnityEngine.UIElements.TextElement>, IStandardPropertyBag<UnityEngine.UIElements.TextElement>
    {
        public UnityEngine_UIElements_TextElementBag() : base(PropertyBags<UnityEngine.UIElements.BindableElement>
            .GetInstance)
        {
            AddProperties(
                new SelfProperty<UnityEngine.UIElements.TextElement>(),
                new DelegateProperty<UnityEngine.UIElements.TextElement, System.String>("text",
                    (UnityEngine.UIElements.TextElement container, out System.String value) => value = container.text,
                    (UnityEngine.UIElements.TextElement container, in System.String value) => container.text = value
                )
            );
        }
    }
}