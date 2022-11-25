using Abg.Properties;

namespace Abg.Bindings
{
    internal class DirectTransfer<TValue> : IValueTransfer
    {
        private readonly IProperty<TValue> source;
        private readonly IProperty<TValue> destination;

        public DirectTransfer(IProperty<TValue> source, IProperty<TValue> destination)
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