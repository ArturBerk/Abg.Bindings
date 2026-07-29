namespace Abg.Bindings.Tests
{
    internal class FloatStringConverter :
        IValueConverter<float, string>,
        IValueConverter<string, float>
    {
        public string Convert(float value) => value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);

        public float Convert(string value) =>
            float.TryParse(value, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var result)
                ? result
                : 0f;
    }

    internal class IntToStringConverter : IValueConverter<int, string>
    {
        public string Convert(int value) => "#" + value;
    }

    internal class ClampConverter : IValueConverter<float, float>
    {
        public float Convert(float value) => value < 0f ? 0f : value > 1f ? 1f : value;
    }
}
