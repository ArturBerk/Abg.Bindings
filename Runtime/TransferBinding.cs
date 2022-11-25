using System;

namespace Abg.Bindings
{
    public interface IBinding : IDisposable
    {
    }

    internal class TransferBinding : IBinding
    {
        private readonly object sourceContainer;
        private readonly object destinationContainer;
        private readonly IValueTransfer valueTransfer;
        internal Disposables subscriptions;

        public TransferBinding(object sourceContainer, object destinationContainer, 
            IValueTransfer valueTransfer)
        {
            this.sourceContainer = sourceContainer;
            this.destinationContainer = destinationContainer;
            this.valueTransfer = valueTransfer;
        }

        public void OnChange()
        {
            valueTransfer.Transfer(sourceContainer, destinationContainer);
        }

        public void Dispose()
        {
            subscriptions.Dispose();
        }
    }
}