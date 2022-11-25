using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class Abg_Bindings_CollectionBindingBag : PropertyBag<Abg.Bindings.CollectionBinding>,
        IStandardPropertyBag<Abg.Bindings.CollectionBinding>
    {
        public Abg_Bindings_CollectionBindingBag() : base(PropertyBags<Abg.Bindings.BindingBase>.GetInstance)
        {
            AddProperties(
                new SelfProperty<Abg.Bindings.CollectionBinding>(),
                new DelegateProperty<Abg.Bindings.CollectionBinding, System.Collections.IList>("Collection",
                    (Abg.Bindings.CollectionBinding container, out System.Collections.IList value) =>
                        value = container.Collection,
                    (Abg.Bindings.CollectionBinding container, in System.Collections.IList value) =>
                        container.Collection = value
                )
            );
        }
    }
}