using UnityEngine;

namespace Abg.Bindings
{
    public class Binding : BindingBase
    {
        [SerializeField] internal bool forwardDataContext = true;
        public override bool ForwardDataContext => forwardDataContext;
    }
}