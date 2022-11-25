using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UI_ButtonBag : PropertyBag<UnityEngine.UI.Button>, IStandardPropertyBag<UnityEngine.UI.Button>
    {
        public UnityEngine_UI_ButtonBag() : base(PropertyBags<UnityEngine.UI.Selectable>.GetInstance)
        {
            AddProperties(
                new SelfProperty<UnityEngine.UI.Button>(),
                new DelegateProperty<UnityEngine.UI.Button, UnityEngine.UI.Button.ButtonClickedEvent>("onClick",
                    (UnityEngine.UI.Button container, out UnityEngine.UI.Button.ButtonClickedEvent value) =>
                        value = container.onClick,
                    (UnityEngine.UI.Button container, in UnityEngine.UI.Button.ButtonClickedEvent value) =>
                        container.onClick = value
                ),
                new ButtonCommandProperty("command")
            );
        }
    }
}