using System;

namespace Abg.Bindings
{
    public interface ICollectionObservable
    {
        event Action OnChanged; 
    }
}