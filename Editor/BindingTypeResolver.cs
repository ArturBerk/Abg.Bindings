using System;
using Abg.Properties;
using UnityEngine;

namespace Abg.Bindings
{
    internal static class BindingTypeResolver
    {
        public static Type Resolve(BindingBase binding)
        {
            if (binding == null) return null;

            Type baseType = binding.dataContextType;
            if (baseType == null)
            {
                var parent = FindParentBinding(binding);
                baseType = Resolve(parent);
            }

            if (baseType == null) return null;

            return ApplyPath(baseType, binding.dataContextPath);
        }

        private static BindingBase FindParentBinding(BindingBase binding)
        {
            Transform parent = binding.transform.parent;
            return parent == null ? null : parent.GetComponentInParent<BindingBase>();
        }

        private static Type ApplyPath(Type baseType, DataContextPath path)
        {
            if (path.Elements == null || path.Elements.Length == 0) return baseType;

            try
            {
                var bag = PropertyBags.InstanceForContainer(baseType);
                if (bag == null) return null;
                var property = bag.GetProperty(new PropertyPath(path.Elements));
                return property?.ValueType;
            }
            catch
            {
                return null;
            }
        }
    }
}
