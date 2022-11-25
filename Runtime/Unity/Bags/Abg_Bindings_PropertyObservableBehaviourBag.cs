
using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class Abg_Bindings_PropertyObservableBehaviourBag : PropertyBag<Abg.Bindings.PropertyObservableBehaviour>, IStandardPropertyBag<Abg.Bindings.PropertyObservableBehaviour>
    {
        
        public Abg_Bindings_PropertyObservableBehaviourBag() : base(PropertyBags<UnityEngine.MonoBehaviour>.GetInstance)
        {
        }
    }
}