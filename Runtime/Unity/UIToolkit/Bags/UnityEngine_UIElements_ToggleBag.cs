using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_ToggleBag : PropertyBag<UnityEngine.UIElements.Toggle>
    {
        public UnityEngine_UIElements_ToggleBag() : base(PropertyBags<UnityEngine.UIElements.BaseBoolField>.GetInstance)
        {
            AddProperties(
                new SelfProperty<UnityEngine.UIElements.Toggle>()
            );
        }
    }
}