using Abg.Properties;

namespace Abg.Bindings
{
    internal class ToStringTransfer<TValue> : IValueTransfer
    {
        private readonly IProperty<TValue> source;
        private readonly IProperty<string> destination;
        private readonly string format;

        public ToStringTransfer(IProperty<TValue> source, IProperty<string> destination, string format)
        {
            this.source = source;
            this.destination = destination;
            this.format = format;
        }

        public void Transfer(object sourceContainer, object destinationContainer)
        {
            source.GetValue(sourceContainer, out var value);
            if (format != null)
            {
                destination.SetValue(destinationContainer, string.Format(format, value));
                return;
            }

            destination.SetValue(destinationContainer, value?.ToString());
        }
    }
}