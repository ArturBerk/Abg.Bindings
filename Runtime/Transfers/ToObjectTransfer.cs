using Abg.Properties;

namespace Abg.Bindings
{
    internal class ToObjectTransfer<TValue> : IValueTransfer
    {
        private readonly IProperty<TValue> source;
        private readonly IProperty<object> destination;

        public ToObjectTransfer(IProperty<TValue> source, IProperty<object> destination)
        {
            this.source = source;
            this.destination = destination;
        }

        public void Transfer(object sourceContainer, object destinationContainer)
        {
            source.GetValue(sourceContainer, out var value);
            destination.SetValue(destinationContainer, value);
        }
    }
}