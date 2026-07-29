using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Abg.Bindings.Tests
{
    public class ValueConvertersTests
    {
        [TearDown]
        public void TearDown()
        {
            ValueConverters.Clear();
        }

        [Test]
        public void Returns_registered_converter_by_name()
        {
            var converter = new FloatStringConverter();
            ValueConverters.Register("FloatString", converter);

            Assert.IsTrue(ValueConverters.TryGet("FloatString", out var found));
            Assert.AreSame(converter, found);
        }

        [Test]
        public void Returns_false_for_unknown_name()
        {
            Assert.IsFalse(ValueConverters.TryGet("Missing", out var found));
            Assert.IsNull(found);
        }

        [Test]
        public void Set_resolves_converter_by_name()
        {
            var converter = new FloatStringConverter();
            ValueConverters.Register("FloatString", converter);

            var parameters = default(BindingParameters);
            parameters.Set("Converter", "FloatString");

            Assert.AreSame(converter, parameters.Converter);
        }

        [Test]
        public void Set_accepts_converter_instance()
        {
            var converter = new FloatStringConverter();

            var parameters = default(BindingParameters);
            parameters.Set<IValueConverter>("Converter", converter);

            Assert.AreSame(converter, parameters.Converter);
        }

        [Test]
        public void Set_leaves_converter_null_for_unknown_name()
        {
            LogAssert.Expect(LogType.Error, "Value converter 'Missing' is not registered");

            var parameters = default(BindingParameters);
            parameters.Set("Converter", "Missing");

            Assert.IsNull(parameters.Converter);
        }
    }
}
