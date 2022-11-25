using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class Abg_Bindings_BindingBaseBag : PropertyBag<Abg.Bindings.BindingBase>, IStandardPropertyBag<Abg.Bindings.BindingBase>
    {
        public Abg_Bindings_BindingBaseBag() : base(PropertyBags<Abg.Bindings.PropertyObservableBehaviour>.GetInstance)
        {
            AddProperties(
                );
        }
    }
}