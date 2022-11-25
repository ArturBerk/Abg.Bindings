using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_ProgressBarBag : PropertyBag<UnityEngine.UIElements.ProgressBar>
    {
        public UnityEngine_UIElements_ProgressBarBag() : base(PropertyBags<UnityEngine.UIElements.AbstractProgressBar>
            .GetInstance)
        {
            AddProperties(
                new SelfProperty<UnityEngine.UIElements.ProgressBar>()
            );
        }
    }
}