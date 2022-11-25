using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_BehaviourBag : PropertyBag<UnityEngine.Behaviour>, IStandardPropertyBag<UnityEngine.Behaviour>
    {
        public UnityEngine_BehaviourBag() : base(PropertyBags<UnityEngine.Component>.GetInstance)
        {
            AddProperties(
                new SelfProperty<UnityEngine.Behaviour>(),
                new DelegateProperty<UnityEngine.Behaviour, System.Boolean>("enabled",
                    (UnityEngine.Behaviour container, out System.Boolean value) => value = container.enabled,
                    (UnityEngine.Behaviour container, in System.Boolean value) => container.enabled = value),
                new DelegateProperty<UnityEngine.Behaviour, System.Boolean>("isActiveAndEnabled",
                    (UnityEngine.Behaviour container, out System.Boolean value) => value = container.isActiveAndEnabled,
                    null)
            );
        }
    }
}