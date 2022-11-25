using System.Runtime.CompilerServices;
using Abg.Bindings;
using Abg.Properties;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Abg.Bindings
{
    internal static class UnityUIInitializer
    {
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void InitializeEditor()
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void Initialize()
#endif
        {
            PropertyBags<TextMeshProUGUI>.Instance = new TMPro_TextMeshProUGUIBag();
            PropertyBags<Button>.Instance = new UnityEngine_UI_ButtonBag();
            PropertyBags<TMP_InputField>.Instance = new TMPro_TMP_InputFieldBag();
            PropertyBags<TMP_Text>.Instance = new TMPro_TMP_TextBag();
            PropertyBags<UIBehaviour>.Instance = new UnityEngine_EventSystems_UIBehaviourBag();
            PropertyBags<Graphic>.Instance = new UnityEngine_UI_GraphicBag();
            PropertyBags<MaskableGraphic>.Instance = new UnityEngine_UI_MaskableGraphicBag();
            PropertyBags<Selectable>.Instance = new UnityEngine_UI_SelectableBag();
            PropertyBags<TMP_InputField>.Instance = new TMPro_TMP_InputFieldBag();
            PropertyBags<TextMeshProUGUI>.Instance = new TMPro_TextMeshProUGUIBag();
            PropertyBags<Image>.Instance = new UnityEngine_UI_ImageBag();

            ChangeNotification.AddStrategies(
                new TMP_InputFieldTextChangedStrategy()
            );
        }
    }
}