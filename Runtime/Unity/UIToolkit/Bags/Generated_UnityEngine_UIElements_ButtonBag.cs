using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_ButtonBag : PropertyBag<UnityEngine.UIElements.Button>, IStandardPropertyBag<UnityEngine.UIElements.Button>
    {
        public UnityEngine_UIElements_ButtonBag() : base(PropertyBags<UnityEngine.UIElements.TextElement>.GetInstance)
        {
            AddProperties(
                new SelfProperty<UnityEngine.UIElements.Button>(),
                new ButtonCommandProperty("command")
            );
        }
    }
}