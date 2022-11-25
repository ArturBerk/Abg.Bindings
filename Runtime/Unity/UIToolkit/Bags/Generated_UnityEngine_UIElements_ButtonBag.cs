namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_ButtonBag : Abg.Properties.PropertyBag<UnityEngine.UIElements.Button>
    {
        public UnityEngine_UIElements_ButtonBag() : base(Abg.Properties.PropertyBags<UnityEngine.UIElements.TextElement>
            .GetInstance)
        {
            AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UIElements.Button>(),
                new ButtonCommandProperty("command")
            );
        }
    }
}