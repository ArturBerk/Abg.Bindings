using System.Runtime.CompilerServices;
using Abg.Bindings;
using Abg.Properties;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Scripting;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

[assembly:AlwaysLinkAssembly]
[assembly:PropertiesExposedForType(typeof(Button))]
[assembly:PropertiesExposedForType(typeof(TextMeshProUGUI))]
[assembly:PropertiesExposedForType(typeof(UIBehaviour))]
[assembly:PropertiesExposedForType(typeof(Selectable))]
[assembly:PropertiesExposedForType(typeof(Slider))]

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
            UnityEngine_UI_ButtonBag.ExposeStandardProperties();
            TMPro_TextMeshProUGUIProperties.ExposeStandardProperties();
            UnityEngine_EventSystems_UIBehaviourProperties.ExposeStandardProperties();
            UnityEngine_UI_SelectableProperties.ExposeStandardProperties();
            UnityEngine_UI_SliderProperties.ExposeStandardProperties();

            ChangeNotification.AddStrategies(
                new TMP_InputFieldTextChangedStrategy(),
                new ToggleIsOnChangedStrategy(),
                new UnityEngine_UI_SliderChangedStrategy()
            );
        }
    }
}