using Abg.Bindings;
using Abg.Properties;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor;
#endif

[assembly:AlwaysLinkAssembly]
[assembly:PropertiesExposedForType(typeof(CollectionView))]
[assembly:PropertiesExposedForType(typeof(ClickableElement))]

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
            Abg_Bindings_CollectionViewBag.ExposeStandardProperties();
            UnityEngine_UIElements_ButtonBag.ExposeStandardProperties();
            Abg_Bindings_ClickableElementBag.ExposeStandardProperties();

            ChangeNotification.AddStrategies(
                new DefaultValueChangedStrategy()
            );
        }
    }
}