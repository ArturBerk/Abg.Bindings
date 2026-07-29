using Abg.Properties;
using NUnit.Framework;

namespace Abg.Bindings.Tests
{
    public class ConverterTransferTests
    {
        private class Model
        {
            public float Value;
            public string Text;
            public int Count;
        }

        private static DelegateProperty<Model, float> ValueProperty() =>
            new DelegateProperty<Model, float>("Value",
                (Model c, out float v) => v = c.Value,
                (Model c, in float v) => c.Value = v);

        private static DelegateProperty<Model, string> TextProperty() =>
            new DelegateProperty<Model, string>("Text",
                (Model c, out string v) => v = c.Text,
                (Model c, in string v) => c.Text = v);

        private static DelegateProperty<Model, int> CountProperty() =>
            new DelegateProperty<Model, int>("Count",
                (Model c, out int v) => v = c.Count,
                (Model c, in int v) => c.Count = v);

        [Test]
        public void Converts_value_in_forward_direction()
        {
            var parameters = default(BindingParameters);
            parameters.Converter = new FloatStringConverter();

            var transfer = PropertyTransferer.CreateTransfer(ValueProperty(), TextProperty(), parameters);

            var source = new Model { Value = 1.5f };
            var destination = new Model();
            transfer.Transfer(source, destination);

            Assert.AreEqual("1.5", destination.Text);
        }

        [Test]
        public void Converts_value_in_reverse_direction_using_second_interface()
        {
            var parameters = default(BindingParameters);
            parameters.Converter = new FloatStringConverter();

            var transfer = PropertyTransferer.CreateTransfer(TextProperty(), ValueProperty(), parameters);

            var source = new Model { Text = "2.5" };
            var destination = new Model();
            transfer.Transfer(source, destination);

            Assert.AreEqual(2.5f, destination.Value);
        }

        [Test]
        public void Applies_converter_when_types_are_equal()
        {
            var parameters = default(BindingParameters);
            parameters.Converter = new ClampConverter();

            var transfer = PropertyTransferer.CreateTransfer(ValueProperty(), ValueProperty(), parameters);

            var source = new Model { Value = 5f };
            var destination = new Model();
            transfer.Transfer(source, destination);

            Assert.AreEqual(1f, destination.Value);
        }

        [Test]
        public void Throws_when_converter_does_not_support_direction()
        {
            var parameters = default(BindingParameters);
            parameters.Converter = new IntToStringConverter();

            Assert.Throws<BindingException>(() =>
                PropertyTransferer.CreateTransfer(TextProperty(), CountProperty(), parameters));
        }

        [Test]
        public void Falls_back_to_automatic_transfer_without_converter()
        {
            var transfer = PropertyTransferer.CreateTransfer(CountProperty(), TextProperty(), default);

            var source = new Model { Count = 7 };
            var destination = new Model();
            transfer.Transfer(source, destination);

            Assert.AreEqual("7", destination.Text);
        }
    }
}
