
using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class Abg_Bindings_PropertyObservableBaseBag : PropertyBag<Abg.Bindings.PropertyObservableBase>, IStandardPropertyBag<Abg.Bindings.PropertyObservableBase>
    {
        
        public Abg_Bindings_PropertyObservableBaseBag() : base(null)
        {
        }
    }
}