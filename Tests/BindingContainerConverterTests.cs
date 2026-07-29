using Abg.Properties;
using NUnit.Framework;
using UnityEngine;

namespace Abg.Bindings.Tests
{
    public class BindingContainerConverterTests
    {
        private class Source
        {
            public float Value;
        }

        private class TargetAsset : ScriptableObject
        {
            public string Text;
        }

        private static bool bagsRegistered;

        [SetUp]
        public void SetUp()
        {
            if (bagsRegistered) return;
            bagsRegistered = true;

            PropertyBags<Source>.Instance.AddProperties(
                new SelfProperty<Source>(),
                new DelegateProperty<Source, float>("Value",
                    (Source c, out float v) => v = c.Value,
                    (Source c, in float v) => c.Value = v));

            PropertyBags<TargetAsset>.Instance.AddProperties(
                new SelfProperty<TargetAsset>(),
                new DelegateProperty<TargetAsset, string>("Text",
                    (TargetAsset c, out string v) => v = c.Text,
                    (TargetAsset c, in string v) => c.Text = v));
        }

        private static BindingContainer CreateContainer(TargetAsset target, IValueConverter converter,
            BindingDirection direction)
        {
            var container = new BindingContainer();
            container.BindingDefinitions = new[]
            {
                new BindingDefinition
                {
                    Target = target,
                    Direction = direction,
                    OneTime = true,
                    SourcePropertyPath = new BindingPropertyPath { Elements = new[] { "Value" } },
                    DestPropertyPath = new BindingPropertyPath { Elements = new[] { "Text" } },
                    Converter = converter
                }
            };
            return container;
        }

        [Test]
        public void Applies_converter_to_destination()
        {
            var target = ScriptableObject.CreateInstance<TargetAsset>();
            var source = new Source { Value = 1.5f };
            var container = CreateContainer(target, new FloatStringConverter(), BindingDirection.ToDestination);

            container.BindProperties(null, source);

            Assert.AreEqual("1.5", target.Text);
            Object.DestroyImmediate(target);
        }

        [Test]
        public void Applies_converter_to_source()
        {
            var target = ScriptableObject.CreateInstance<TargetAsset>();
            target.Text = "2.5";
            var source = new Source();
            var container = CreateContainer(target, new FloatStringConverter(), BindingDirection.ToSource);

            container.BindProperties(null, source);

            Assert.AreEqual(2.5f, source.Value);
            Object.DestroyImmediate(target);
        }

        [Test]
        public void Works_without_converter()
        {
            var target = ScriptableObject.CreateInstance<TargetAsset>();
            var source = new Source { Value = 3f };
            var container = CreateContainer(target, null, BindingDirection.ToDestination);

            container.BindProperties(null, source);

            Assert.AreEqual("3", target.Text);
            Object.DestroyImmediate(target);
        }
    }
}
