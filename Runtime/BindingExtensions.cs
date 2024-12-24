using System;
using Abg.Properties;

namespace Abg.Bindings
{
    public static class BindingExtensions
    {
        public static IBinding Bind<TDestination>(this (TDestination destination, string destinationPath) dest,
            object source, PropertyPath sourcePath, BindingParameters parameters, IChangeNotificationStrategy sourceChangeNotificationStrategy = null)
            where TDestination : class
        {
            return Bind(dest.destination, dest.destinationPath, source, sourcePath, parameters, sourceChangeNotificationStrategy);
        }

        public static void Transfer(this object destination, PropertyPath destinationPath, 
            object source, PropertyPath sourcePath, BindingParameters parameters)
        {
            IPropertyBag sourcePropertyBag = PropertyBags.InstanceForContainer(source.GetType());
            if (sourcePropertyBag == null) throw new Exception($"Property bag for type {source.GetType()} not defined");
            IPropertyBag destPropertyBag = PropertyBags.InstanceForContainer(destination.GetType());
            if (destPropertyBag == null) throw new Exception($"Property bag for type {destination.GetType()} not defined");
            
            var sourceProperty = sourcePropertyBag.GetProperty(sourcePath);
            var destProperty = destPropertyBag.GetProperty(destinationPath);

            var transfer = PropertyTransferer.CreateTransfer(sourceProperty, destProperty, parameters);
            transfer.Transfer(source, destination);
        }
        
        public static IBinding Bind(this object destination, PropertyPath destinationPath,
            object source, PropertyPath sourcePath, BindingParameters parameters, IChangeNotificationStrategy sourceChangeNotificationStrategy = null)
        {
            IPropertyBag sourcePropertyBag = PropertyBags.InstanceForContainer(source.GetType());
            if (sourcePropertyBag == null) throw new Exception($"Property bag for type {source.GetType()} not defined");
            IPropertyBag destPropertyBag = PropertyBags.InstanceForContainer(destination.GetType());
            if (destPropertyBag == null) throw new Exception($"Property bag for type {destination.GetType()} not defined");
            
            var sourceProperty = sourcePropertyBag.GetProperty(sourcePath);
            var destProperty = destPropertyBag.GetProperty(destinationPath);

            var transfer = PropertyTransferer.CreateTransfer(sourceProperty, destProperty, parameters);
            var binding = new TransferBinding(source, destination, transfer);
            
            PropertySubscriber.SubscribeOnChanges(source, sourceProperty, binding.OnChange, 
                sourceChangeNotificationStrategy, ref binding.subscriptions);
            
            binding.OnChange();
            return binding;
        }
    }
}