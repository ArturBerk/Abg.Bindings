using System;
using System.Collections.Generic;
using Abg.Properties;
using UnityEditor;

namespace Abg.Bindings
{
    internal static class ConverterTypeResolver
    {
        public static Type ResolveValueType(IContainerTypeProvider provider, string[] elements)
        {
            var containerType = provider?.GetContainerType();
            if (containerType == null || elements == null || elements.Length == 0) return null;

            try
            {
                var bag = PropertyBags.InstanceForContainer(containerType);
                return bag?.GetProperty(new PropertyPath(elements))?.ValueType;
            }
            catch
            {
                return null;
            }
        }

        public static List<Type> GetConverterTypes(Type sourceValueType, Type destinationValueType)
        {
            var result = new List<Type>();
            foreach (var type in TypeCache.GetTypesDerivedFrom<IValueConverter>())
            {
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition) continue;
                if (!Attribute.IsDefined(type, typeof(SerializableAttribute))) continue;
                if (type.GetConstructor(Type.EmptyTypes) == null) continue;
                if (!IsCompatible(type, sourceValueType, destinationValueType)) continue;
                result.Add(type);
            }

            result.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            return result;
        }

        private static bool IsCompatible(Type converterType, Type sourceValueType, Type destinationValueType)
        {
            if (sourceValueType == null || destinationValueType == null) return true;

            foreach (var i in converterType.GetInterfaces())
            {
                if (!i.IsGenericType || i.GetGenericTypeDefinition() != typeof(IValueConverter<,>)) continue;
                var arguments = i.GetGenericArguments();
                if (arguments[0] == sourceValueType && arguments[1] == destinationValueType) return true;
            }

            return false;
        }
    }
}
