using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_ComponentBag : PropertyBag<UnityEngine.Component>, IStandardPropertyBag<UnityEngine.Component>
    {
        public UnityEngine_ComponentBag() : base(PropertyBags<UnityEngine.Object>.GetInstance)
        {
            AddProperties(
                new SelfProperty<UnityEngine.Component>(),
                new DelegateProperty<UnityEngine.Component, UnityEngine.Transform>("transform",
                    (UnityEngine.Component container, out UnityEngine.Transform value) => value = container.transform,
                    null
                ), new DelegateProperty<UnityEngine.Component, UnityEngine.GameObject>("gameObject",
                    (UnityEngine.Component container, out UnityEngine.GameObject value) => value = container.gameObject,
                    null
                ), new DelegateProperty<UnityEngine.Component, System.String>("tag",
                    (UnityEngine.Component container, out System.String value) => value = container.tag,
                    (UnityEngine.Component container, in System.String value) => container.tag = value
                )
            );
        }
    }
}