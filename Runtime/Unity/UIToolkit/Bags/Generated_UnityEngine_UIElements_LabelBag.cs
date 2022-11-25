
using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UIElements_LabelBag : PropertyBag<UnityEngine.UIElements.Label>, IStandardPropertyBag<UnityEngine.UIElements.Label>
    {
        
        public UnityEngine_UIElements_LabelBag() : base(PropertyBags<UnityEngine.UIElements.TextElement>.GetInstance)
        {
            AddProperties(new SelfProperty<UnityEngine.UIElements.Label>());
        }
    }
}