using System;
using UnityEngine;

namespace Abg.Bindings
{
    [Serializable]
    internal struct TypeData : ISerializationCallbackReceiver
    {
        [SerializeField] private string typeFullName;

        private Type type;

        public TypeData(string typeFullName)
        {
            this.typeFullName = typeFullName;
            this.type = null;
        }
        
        private TypeData(Type type)
        {
            this.typeFullName = GetFullName(type);
            this.type = type;
        }

        public static implicit operator Type(TypeData type)
        {
            return type.type;
        }

        public static implicit operator TypeData(Type type)
        {
            return new TypeData(type);
        }

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
            type = typeFullName != null ? Type.GetType(typeFullName) : null;
        }

        public static string GetFullName(Type type)
        {
            if (type == null) return null;
            return $"{type.FullName}, {type.Assembly.GetName().Name}";
        }
    }
}