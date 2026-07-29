using System.Collections.Generic;

namespace Abg.Bindings
{
    public struct BindingParameters
    {
        private string format;
        private IValueConverter converter;
        private Dictionary<string, object> parameters;

        public IValueConverter Converter
        {
            get => converter;
            set => converter = value;
        }

        public void Set<T>(string parameterName, T parameterValue)
        {
            if (parameterName == "Format" && typeof(T) == typeof(string))
            {
                format = (string)(object)parameterValue;
                return;
            }

            if (parameterName == "Converter")
            {
                switch (parameterValue)
                {
                    case IValueConverter converterValue:
                        converter = converterValue;
                        return;
                    case string converterName:
                        if (ValueConverters.TryGet(converterName, out var registeredConverter))
                            converter = registeredConverter;
                        else
                            BindingDiagnostic.Error($"Value converter \'{converterName}\' is not registered");
                        return;
                }
            }

            parameters ??= new Dictionary<string, object>();
            parameters[parameterName] = parameterValue;
        }

        public bool TryGet<T>(string parameterName, out T parameterValue)
        {
            if (parameterName == "Format" && typeof(T) == typeof(string))
            {
                parameterValue = (T)(object)format;
                return format != null;
            }

            if (parameters == null || !parameters.TryGetValue(parameterName, out object value) || value is not T typedValue)
            {
                parameterValue = default;
                return false;
            }

            parameterValue = typedValue;
            return true;
        }

        public T GetOrDefault<T>(string parameterName, T defaultValue = default)
        {
            if (TryGet(parameterName, out T value))
                return value;
            return defaultValue;
        }
    }
}