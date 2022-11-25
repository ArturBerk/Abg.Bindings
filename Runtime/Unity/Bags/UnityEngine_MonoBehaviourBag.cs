using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_MonoBehaviourBag : PropertyBag<UnityEngine.MonoBehaviour>, IStandardPropertyBag<UnityEngine.MonoBehaviour>
    {
        public UnityEngine_MonoBehaviourBag() : base(PropertyBags<UnityEngine.Behaviour>.GetInstance)
        {
            AddProperties(
                new SelfProperty<UnityEngine.MonoBehaviour>(),
                new DelegateProperty<UnityEngine.MonoBehaviour, System.Boolean>("useGUILayout",
                    (UnityEngine.MonoBehaviour container, out System.Boolean value) => value = container.useGUILayout,
                    (UnityEngine.MonoBehaviour container, in System.Boolean value) => container.useGUILayout = value)
            );
        }
    }
}