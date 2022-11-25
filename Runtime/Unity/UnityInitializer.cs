using System.Runtime.CompilerServices;
using Abg.Bindings;
using Abg.Properties;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

[assembly:InternalsVisibleTo("Abg.Bindings.Editor")]
[assembly:ExposePropertiesType(typeof(Vector2))]
[assembly:ExposePropertiesType(typeof(Vector3))]
[assembly:ExposePropertiesType(typeof(Vector4))]
[assembly:ExposePropertiesType(typeof(Vector2Int))]
[assembly:ExposePropertiesType(typeof(Vector3Int))]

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
            PropertyBags<Object>.Instance = new UnityEngine_ObjectBag();
            PropertyBags<MonoBehaviour>.Instance = new UnityEngine_MonoBehaviourBag();
            PropertyBags<Component>.Instance = new UnityEngine_ComponentBag();
            PropertyBags<Behaviour>.Instance = new UnityEngine_BehaviourBag();
            PropertyBags<PropertyObservableBehaviour>.Instance = new Abg_Bindings_PropertyObservableBehaviourBag();
            PropertyBags<PropertyObservableBase>.Instance = new Abg_Bindings_PropertyObservableBaseBag();
            PropertyBags<BindingBase>.Instance = new Abg_Bindings_BindingBaseBag();
            PropertyBags<CollectionBinding>.Instance = new Abg_Bindings_CollectionBindingBag();
            
            PropertyBags<Transform>.Instance = new UnityEngine_TransformBag();
            
            BindingDiagnostic.LogHandler += OnLog;
        }

        private static void OnLog(LogEvent evt)
        {
            switch (evt.Level)
            {
                case LogLevel.Info:
                    Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, evt.Message);
                    break;
                case LogLevel.Warning:
                    Debug.LogFormat(LogType.Warning, LogOption.NoStacktrace, null, evt.Message);
                    break;
                case LogLevel.Error:
                    if (evt.Exception != null)
                        Debug.LogException(evt.Exception);
                    else
                        Debug.LogError(evt.Message);
                    break;
            }
        }
    }
}