using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_ButtonBag : Abg.Properties.PropertyBag<UnityEngine.UIElements.Button>
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<Button>.Instance.AddProperties(
                new ButtonCommandProperty("command")
            );
        }
    }
}