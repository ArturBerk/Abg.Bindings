using System.Runtime.CompilerServices;
using Abg.Bindings;
using Abg.Properties;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

[assembly:InternalsVisibleTo("Abg.Bindings.Editor")]
[assembly:ExposePropertiesFromType(typeof(Vector2))]
[assembly:ExposePropertiesFromType(typeof(Vector3))]
[assembly:ExposePropertiesFromType(typeof(Vector4))]
[assembly:ExposePropertiesFromType(typeof(Vector2Int))]
[assembly:ExposePropertiesFromType(typeof(Vector3Int))]

[assembly:PropertiesExposedForType(typeof(PropertyObservableBehaviour))]
[assembly:PropertiesExposedForType(typeof(PropertyObservableBase))]
[assembly:PropertiesExposedForType(typeof(BindingBase))]
[assembly:PropertiesExposedForType(typeof(CollectionBinding))]

namespace Abg.Bindings
{
    internal static class UnityInitializer
    {
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void InitializeEditor()
#else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void Initialize()
#endif
        {
            Abg_Bindings_CollectionBindingBag.ExposeStandardProperties();
            
            BindingDiagnostic.LogHandler += OnLog;
        }

        private static void OnLog(LogEvent evt)
        {
            switch (evt.Level)
            {
                case LogLevel.Info:
                    Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, evt.Context as Object, evt.Message);
                    break;
                case LogLevel.Warning:
                    Debug.LogFormat(LogType.Warning, LogOption.NoStacktrace, evt.Context as Object, evt.Message);
                    break;
                case LogLevel.Error:
                    if (evt.Exception != null)
                        Debug.LogException(evt.Exception, evt.Context as Object);
                    else
                        Debug.LogError(evt.Message, evt.Context as Object);
                    break;
            }
        }
    }
}