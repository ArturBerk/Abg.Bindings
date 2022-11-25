using Abg.Properties;

namespace Abg.Bindings
{
    internal class CastTransfer<TSourceValue, TDestValue> : IValueTransfer
    {
        private readonly IProperty<TSourceValue> source;
        private readonly IProperty<TDestValue> destination;

        public CastTransfer(IProperty<TSourceValue> source, IProperty<TDestValue> destination)
        {
            this.source = source;
            this.destination = destination;
        }

        public void Transfer(object sourceContainer, object destinationContainer)
        {
            source.GetValue(sourceContainer, out var value);
            destination.SetValue(destinationContainer, (TDestValue)(object)value);
        }
    }
}