namespace Abg.Bindings
{
    [UnityEngine.Scripting.PreserveAttribute]
    internal static class UnityEngine_UI_SelectableProperties
    {
        public static void ExposeStandardProperties()
        {
            var propertyBag = Abg.Properties.PropertyBags<UnityEngine.UI.Selectable>.Instance;
            propertyBag.AddProperties(
                new Abg.Properties.SelfProperty<UnityEngine.UI.Selectable>(),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,UnityEngine.UI.Navigation>("navigation",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.Navigation value) => value = container.navigation,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.Navigation value) => container.navigation = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,UnityEngine.UI.Selectable.Transition>("transition",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.Selectable.Transition value) => value = container.transition,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.Selectable.Transition value) => container.transition = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,UnityEngine.UI.ColorBlock>("colors",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.ColorBlock value) => value = container.colors,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.ColorBlock value) => container.colors = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,UnityEngine.UI.SpriteState>("spriteState",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.SpriteState value) => value = container.spriteState,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.SpriteState value) => container.spriteState = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,UnityEngine.UI.AnimationTriggers>("animationTriggers",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.AnimationTriggers value) => value = container.animationTriggers,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.AnimationTriggers value) => container.animationTriggers = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,UnityEngine.UI.Graphic>("targetGraphic",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.Graphic value) => value = container.targetGraphic,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.Graphic value) => container.targetGraphic = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,bool>("interactable",
                    (UnityEngine.UI.Selectable container, out bool value) => value = container.interactable,
                    (UnityEngine.UI.Selectable container, in bool value) => container.interactable = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,UnityEngine.UI.Image>("image",
                    (UnityEngine.UI.Selectable container, out UnityEngine.UI.Image value) => value = container.image,
                    (UnityEngine.UI.Selectable container, in UnityEngine.UI.Image value) => container.image = value),
                new Abg.Properties.DelegateProperty<UnityEngine.UI.Selectable,UnityEngine.Animator>("animator",
                    (UnityEngine.UI.Selectable container, out UnityEngine.Animator value) => value = container.animator,
                    null)
            );
        }
    }
}