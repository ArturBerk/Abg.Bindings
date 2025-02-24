using System;

namespace Abg.Bindings
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class BindingTargetAttribute : Attribute
    {
        public readonly string Path;

        public BindingTargetAttribute(string path = null)
        {
            Path = path;
        }
    }
}