using System.Collections;
using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class Abg_Bindings_CollectionViewBag
    {
        public static void ExposeStandardProperties()
        {
            PropertyBags<CollectionView>.Instance.AddProperties(
                new Abg.Properties.SelfProperty<CollectionView>(),
                new Abg.Properties.DelegateProperty<CollectionView, IList>("Collection",
                    (CollectionView container, out IList value) => value = container.Collection,
                    (CollectionView container, in IList value) => container.Collection = value
                )
            );
        }
    }
}