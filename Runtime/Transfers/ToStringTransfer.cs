using Abg.Properties;

namespace Abg.Bindings
{
    internal class ToStringTransfer<TValue> : IValueTransfer
    {
        private readonly IProperty<TValue> source;
        private readonly IProperty<string> destination;

        public ToStringTransfer(IProperty<TValue> source, IProperty<string> destination)
        {
            this.source = source;
            this.destination = destination;
        }

        public void Transfer(object sourceContainer, object destinationContainer)
        {
            source.GetValue(sourceContainer, out var value);
            destination.SetValue(destinationContainer, value?.ToString() ?? string.Empty);
        }
    }
}