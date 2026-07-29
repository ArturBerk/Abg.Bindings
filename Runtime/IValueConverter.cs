namespace Abg.Bindings
{
    /// <summary>
    /// Marker interface. Used as the serialized field type and as the type cache root.
    /// Implement <see cref="IValueConverter{TSource,TDestination}"/> instead.
    /// </summary>
    public interface IValueConverter
    {
    }

    /// <summary>
    /// Converts a value transferred from a source property to a destination property.
    /// A single instance is shared between all users of a binding definition, so implementations must be stateless.
    /// Implement the interface twice with swapped type arguments to support both binding directions.
    /// </summary>
    public interface IValueConverter<TSource, TDestination> : IValueConverter
    {
        TDestination Convert(TSource value);
    }
}
