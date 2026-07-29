using System.Collections.Generic;

namespace Abg.Bindings
{
    public static class ValueConverters
    {
        private static readonly Dictionary<string, IValueConverter> converters =
            new Dictionary<string, IValueConverter>();

        public static void Register(string name, IValueConverter converter)
        {
            lock (converters)
            {
                converters[name] = converter;
            }
        }

        public static bool TryGet(string name, out IValueConverter converter)
        {
            lock (converters)
            {
                return converters.TryGetValue(name, out converter);
            }
        }

        public static void Clear()
        {
            lock (converters)
            {
                converters.Clear();
            }
        }
    }
}
