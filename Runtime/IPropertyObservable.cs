using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Abg.Bindings
{
    public interface IPropertyObservable
    {
        event Action<string> PropertyChanged;
    }

    public abstract class PropertyObservableBase : IPropertyObservable
    {
        public event Action<string> PropertyChanged;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected bool Set<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            PropertyChanged?.Invoke(propertyName);
            return true;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(propertyName);
        }
    }
}