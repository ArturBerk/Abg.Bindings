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


[assembly:PropertiesExposedForType(typeof(Button))]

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

            ChangeNotification.AddStrategies(
                new TMP_InputFieldTextChangedStrategy()
            );
        }
    }
}