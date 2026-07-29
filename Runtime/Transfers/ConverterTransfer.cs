using Abg.Properties;

namespace Abg.Bindings
{
    internal class ConverterTransfer<TSourceValue, TDestValue> : IValueTransfer
    {
        private readonly IProperty<TSourceValue> source;
        private readonly IProperty<TDestValue> destination;
        private readonly IValueConverter<TSourceValue, TDestValue> converter;

        public ConverterTransfer(IProperty<TSourceValue> source, IProperty<TDestValue> destination,
            IValueConverter<TSourceValue, TDestValue> converter)
        {
            this.source = source;
            this.destination = destination;
            this.converter = converter;
        }

        public void Transfer(object sourceContainer, object destinationContainer)
        {
            source.GetValue(sourceContainer, out var value);
            destination.SetValue(destinationContainer, converter.Convert(value));
        }
    }
}
