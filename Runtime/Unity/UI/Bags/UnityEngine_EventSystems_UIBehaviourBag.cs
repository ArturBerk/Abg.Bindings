using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_EventSystems_UIBehaviourBag : PropertyBag<UnityEngine.EventSystems.UIBehaviour>, IStandardPropertyBag<UnityEngine.EventSystems.UIBehaviour>
    {
        
        public UnityEngine_EventSystems_UIBehaviourBag() : base(PropertyBags<UnityEngine.MonoBehaviour>.GetInstance)
        {
        }
    }
}