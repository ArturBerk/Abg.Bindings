using Abg.Properties;

using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Abg.Bindings
{
    internal static class UnityUIToolkitInitializer
    {
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void InitializeEditor()
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void Initialize()
#endif
        {
            PropertyBags<Label>.Instance = new UnityEngine_UIElements_LabelBag();
            PropertyBags<Button>.Instance = new UnityEngine_UIElements_ButtonBag();
            PropertyBags<TextElement>.Instance = new UnityEngine_UIElements_TextElementBag();
            PropertyBags<VisualElement>.Instance = new UnityEngine_UIElements_VisualElementBag();
            PropertyBags<CollectionView>.Instance = new Abg_Bindings_CollectionViewBag();
            PropertyBags<BaseField<bool>>.Instance = new UnityEngine_UIElements_BaseField_bool_Bag();
            PropertyBags<BaseBoolField>.Instance = new UnityEngine_UIElements_BaseBoolFieldBag();
            PropertyBags<Toggle>.Instance = new UnityEngine_UIElements_ToggleBag();
            PropertyBags<AbstractProgressBar>.Instance = new UnityEngine_UIElements_AbstractProgressBarBag();
            PropertyBags<ProgressBar>.Instance = new UnityEngine_UIElements_ProgressBarBag();

            ChangeNotification.AddStrategies(
                new DefaultValueChangedStrategy()
            );
        }
    }
}