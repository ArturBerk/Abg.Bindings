using System.Collections;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class Abg_Bindings_CollectionViewBag : Abg.Properties.PropertyBag<Abg.Bindings.CollectionView>
    {
        public Abg_Bindings_CollectionViewBag() : base(Abg.Properties
            .PropertyBags<UnityEngine.UIElements.BindableElement>.GetInstance)
        {
            AddProperties(
                new Abg.Properties.SelfProperty<CollectionView>(),
                new Abg.Properties.DelegateProperty<CollectionView, IList>("Collection",
                    (CollectionView container, out IList value) => value = container.Collection,
                    (CollectionView container, in IList value) => container.Collection = value
                )
            );
        }
    }
}