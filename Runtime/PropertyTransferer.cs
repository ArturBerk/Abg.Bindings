using System;
using System.Threading;
using Abg.Properties;

namespace Abg.Bindings
{
    public class PropertyTransferer : IPropertyHandler
    {
        private static readonly ThreadLocal<PropertyTransferer> binder =
            new ThreadLocal<PropertyTransferer>(() => new PropertyTransferer());

        public static IValueTransfer CreateTransfer(IProperty source, IProperty destination, BindingParameters parameters)
        {
            if (parameters.Converter != null)
            {
                PropertyTransferer propertyTransferer = binder.Value;
                propertyTransferer.mode = Mode.Convert;
                propertyTransferer.sourceProperty = source;
                propertyTransferer.converter = parameters.Converter;
                try
                {
                    destination.Handle(propertyTransferer);
                }
                finally
                {
                    propertyTransferer.converter = null;
                }

                return propertyTransferer.transfer;
            }

            if (source.ValueType != destination.ValueType)
            {
                if (source.ValueType == typeof(object))
                {
                    PropertyTransferer propertyTransferer = binder.Value;
                    propertyTransferer.mode = Mode.FromObject;
                    propertyTransferer.sourceProperty = source;
                    destination.Handle(propertyTransferer);
                    return propertyTransferer.transfer;
                } 
                if (destination.ValueType == typeof(string))
                {
                    PropertyTransferer propertyTransferer = binder.Value;
                    propertyTransferer.mode = Mode.ToString;
                    propertyTransferer.toStringFormat = parameters.GetOrDefault<string>("Format");
                    propertyTransferer.sourceProperty = destination;
                    source.Handle(propertyTransferer);
                    return propertyTransferer.transfer;
                }
                if (destination.ValueType == typeof(object))
                {
                    PropertyTransferer propertyTransferer = binder.Value;
                    propertyTransferer.mode = Mode.ToObject;
                    propertyTransferer.sourceProperty = destination;
                    source.Handle(propertyTransferer);
                    return propertyTransferer.transfer;
                }
                if (destination.ValueType.IsAssignableFrom(source.ValueType) 
                    || source.ValueType.IsAssignableFrom(destination.ValueType))
                {
                    PropertyTransferer propertyTransferer = binder.Value;
                    propertyTransferer.mode = Mode.Cast;
                    propertyTransferer.sourceProperty = source;
                    destination.Handle(propertyTransferer);
                    return propertyTransferer.transfer;
                }
                if (destination.ValueType.IsEnum && source.ValueType == Enum.GetUnderlyingType(destination.ValueType)
                         || source.ValueType.IsEnum && destination.ValueType == Enum.GetUnderlyingType(source.ValueType))
                {
                        PropertyTransferer propertyTransferer = binder.Value;
                        propertyTransferer.mode = Mode.Cast;
                        propertyTransferer.sourceProperty = source;
                        destination.Handle(propertyTransferer);
                        return propertyTransferer.transfer;
                }
                
                throw new BindingException(
                    $"Cant bind property {source.ContainerType}.{source.Path} ({source.ValueType}) to {destination.ContainerType}.{destination.Path} ({destination.ValueType})");
            }

            {
                PropertyTransferer propertyTransferer = binder.Value;
                propertyTransferer.mode = Mode.Direct;
                propertyTransferer.sourceProperty = source;
                destination.Handle(propertyTransferer);
                return propertyTransferer.transfer;
            }
        }

        private IProperty sourceProperty;
        private IValueTransfer transfer;
        private Mode mode = Mode.Direct;
        private string toStringFormat;
        private IValueConverter converter;

        public void Handle<TValue>(IProperty<TValue> destination)
        {
            switch (mode)
            {
                case Mode.Direct:
                    transfer = new DirectTransfer<TValue>((IProperty<TValue>)sourceProperty, destination);
                    break;
                case Mode.FromObject:
                    transfer = new FromObjectTransfer<TValue>((IProperty<object>)sourceProperty, destination);
                    break;
                case Mode.ToObject:
                    transfer = new ToObjectTransfer<TValue>(destination, (IProperty<object>)sourceProperty);
                    break;
                case Mode.ToString:
                    transfer = new ToStringTransfer<TValue>(destination, (IProperty<string>)sourceProperty, toStringFormat);
                    break;
                case Mode.Cast:
                    transfer = CastTransferer<TValue>.CreateCastTransfer(sourceProperty, destination);
                    break;
                case Mode.Convert:
                    transfer = ConverterTransferer<TValue>.CreateConverterTransfer(sourceProperty, destination, converter);
                    break;
            }
        }

        private class CastTransferer<TDestinationValue> : IPropertyHandler
        {
            private static readonly ThreadLocal<CastTransferer<TDestinationValue>> binder =
                new ThreadLocal<CastTransferer<TDestinationValue>>(() => new CastTransferer<TDestinationValue>());

            public static IValueTransfer CreateCastTransfer(IProperty sourceProperty, IProperty<TDestinationValue> destination)
            {
                var t = binder.Value;
                t.destinationProperty = destination;
                sourceProperty.Handle(t);
                return t.transfer;
            }
            
            private IProperty<TDestinationValue> destinationProperty;
            private IValueTransfer transfer;

            public void Handle<TSourceValue>(IProperty<TSourceValue> sourceProperty)
            {
                transfer = new CastTransfer<TSourceValue, TDestinationValue>(sourceProperty, destinationProperty);
            }
        }

        private class ConverterTransferer<TDestinationValue> : IPropertyHandler
        {
            private static readonly ThreadLocal<ConverterTransferer<TDestinationValue>> binder =
                new ThreadLocal<ConverterTransferer<TDestinationValue>>(() => new ConverterTransferer<TDestinationValue>());

            public static IValueTransfer CreateConverterTransfer(IProperty sourceProperty,
                IProperty<TDestinationValue> destination, IValueConverter converter)
            {
                var t = binder.Value;
                t.destinationProperty = destination;
                t.converter = converter;
                try
                {
                    sourceProperty.Handle(t);
                }
                finally
                {
                    t.converter = null;
                }

                return t.transfer;
            }

            private IProperty<TDestinationValue> destinationProperty;
            private IValueConverter converter;
            private IValueTransfer transfer;

            public void Handle<TSourceValue>(IProperty<TSourceValue> sourceProperty)
            {
                if (converter is not IValueConverter<TSourceValue, TDestinationValue> typedConverter)
                    throw new BindingException(
                        $"Converter {converter.GetType()} can't convert {typeof(TSourceValue)} to {typeof(TDestinationValue)}");
                transfer = new ConverterTransfer<TSourceValue, TDestinationValue>(
                    sourceProperty, destinationProperty, typedConverter);
            }
        }

        private enum Mode
        {
            Direct,
            Cast,
            FromObject,
            ToObject,
            ToString,
            Convert
        }
    }

    public class BindingException : Exception
    {
        public BindingException(string message) : base(message)
        {
        }
    }
}