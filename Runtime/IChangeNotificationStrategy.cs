using System;

namespace Abg.Bindings
{
    public interface IChangeNotificationStrategy
    {
        void Subscribe(object container, string property, Action onChange, ref Disposables disposables);
    }
}