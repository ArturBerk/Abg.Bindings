using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class Abg_Bindings_CollectionBindingBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<CollectionBinding>.Instance.AddProperties(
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
    
    // [UnityEngine.Scripting.PreserveAttribute]
    // internal static class UnityEngine_GameObject
    // {
    //     public static void ExposeStandardProperties()
    //     {
    //         PropertyBags<UnityEngine.GameObject>.Instance.AddProperties(
    //             new SelfProperty<UnityEngine.GameObject>(),
    //             new DelegateProperty<UnityEngine.GameObject, bool>("active",
    //                 (Abg.Bindings.CollectionBinding container, out System.Collections.IList value) =>
    //                     value = container.Collection,
    //                 (Abg.Bindings.CollectionBinding container, in System.Collections.IList value) =>
    //                     container.Collection = value
    //             )
    //         );
    //     }
    // }
}