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
                new DelegateProperty<UnityEngine.UIElements.Button, ICommand>("command",
                    (UnityEngine.UIElements.Button container, out ICommand value) => value = container.GetCommand(),
                    (UnityEngine.UIElements.Button container, in ICommand value) => container.SetCommand(value))
            );
        }
    }
}