using Abg.Properties;

namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal class UnityEngine_UI_MaskableGraphicBag : PropertyBag<UnityEngine.UI.MaskableGraphic>, IStandardPropertyBag<UnityEngine.UI.MaskableGraphic>
    {
        public UnityEngine_UI_MaskableGraphicBag() : base(PropertyBags<UnityEngine.UI.Graphic>.GetInstance)
        {
            AddProperties(
                new DelegateProperty<UnityEngine.UI.MaskableGraphic,
                    UnityEngine.UI.MaskableGraphic.CullStateChangedEvent>("onCullStateChanged",
                    (UnityEngine.UI.MaskableGraphic container,
                            out UnityEngine.UI.MaskableGraphic.CullStateChangedEvent value) =>
                        value = container.onCullStateChanged,
                    (UnityEngine.UI.MaskableGraphic container,
                            in UnityEngine.UI.MaskableGraphic.CullStateChangedEvent value) =>
                        container.onCullStateChanged = value
                ), new DelegateProperty<UnityEngine.UI.MaskableGraphic, System.Boolean>("maskable",
                    (UnityEngine.UI.MaskableGraphic container, out System.Boolean value) => value = container.maskable,
                    (UnityEngine.UI.MaskableGraphic container, in System.Boolean value) => container.maskable = value
                ), new DelegateProperty<UnityEngine.UI.MaskableGraphic, System.Boolean>("isMaskingGraphic",
                    (UnityEngine.UI.MaskableGraphic container, out System.Boolean value) =>
                        value = container.isMaskingGraphic,
                    (UnityEngine.UI.MaskableGraphic container, in System.Boolean value) =>
                        container.isMaskingGraphic = value
                )
            );
        }
    }
}