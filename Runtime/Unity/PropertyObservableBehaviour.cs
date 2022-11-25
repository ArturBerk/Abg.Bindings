using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Abg.Bindings
{
    public abstract class PropertyObservableBehaviour : MonoBehaviour, IPropertyObservable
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
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(propertyName);
        }
    }
}