namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_LabelBag : Abg.Properties.PropertyBag<UnityEngine.UIElements.Label>
    {
        public UnityEngine_UIElements_LabelBag() : base(Abg.Properties.PropertyBags<UnityEngine.UIElements.TextElement>
            .GetInstance)
        {
            AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UIElements.Label>()
            );
        }
    }
}