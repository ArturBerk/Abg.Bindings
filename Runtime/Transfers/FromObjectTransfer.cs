using Abg.Properties;

namespace Abg.Bindings
{
    internal class FromObjectTransfer<TValue> : IValueTransfer
    {
        private readonly IProperty<object> source;
        private readonly IProperty<TValue> destination;

        public FromObjectTransfer(IProperty<object> source, IProperty<TValue> destination)
        {
            this.source = source;
            this.destination = destination;
        }

        public void Transfer(object sourceContainer, object destinationContainer)
        {
            source.GetValue(sourceContainer, out var value);
            destination.SetValue(destinationContainer, (TValue)value);
        }
    }
}