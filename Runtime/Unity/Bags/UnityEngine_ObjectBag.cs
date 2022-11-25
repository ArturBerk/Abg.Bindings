using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_ObjectBag : PropertyBag<UnityEngine.Object>, IStandardPropertyBag<UnityEngine.Object>
    {
        public UnityEngine_ObjectBag() : base(null)
        {
            AddProperties(
                new SelfProperty<UnityEngine.Object>(), new DelegateProperty<UnityEngine.Object, System.String>("name",
                    (UnityEngine.Object container, out System.String value) => value = container.name,
                    (UnityEngine.Object container, in System.String value) => container.name = value),
                new DelegateProperty<UnityEngine.Object, UnityEngine.HideFlags>("hideFlags",
                    (UnityEngine.Object container, out UnityEngine.HideFlags value) => value = container.hideFlags,
                    (UnityEngine.Object container, in UnityEngine.HideFlags value) => container.hideFlags = value)
            );
        }
    }
}