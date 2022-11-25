using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class Abg_Bindings_ClickableElementBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<ClickableElement>.Instance.AddProperties(
                new Abg.Properties.SelfProperty<Abg.Bindings.ClickableElement>(),
                new DelegateProperty<Abg.Bindings.ClickableElement, ICommand>("command",
                    (ClickableElement container, out ICommand value) => value = container.GetCommand(),
                    (ClickableElement container, in ICommand value) => container.SetCommand(value))
            );
        }
    }
}