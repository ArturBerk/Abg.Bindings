using System;
using System.Text.RegularExpressions;
using Abg.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public static class BindableBinder
    {
        private static Regex bindingRegex = new Regex(@"\s*([\w\.]*)\s*(\+=\+|\+=|=\+|=)\s*([\w\.]*)\s*,{0,1}\s*");

        public static void Unbind(this VisualElement ve, bool forward)
        {
            var bindable = ve as IBindable;
            if (bindable != null)
            {
                bindable.binding?.Release();
                bindable.binding = null;
            }

            if (ve is IBindingBarrier) return;
            if (forward) ForwardUnbind(ve);
        }

        private static void ForwardUnbind(VisualElement visualElement)
        {
            if (visualElement == null) return;
            for (int i = 0; i < visualElement.childCount; i++)
            {
                Unbind(visualElement[i], true);
            }
        }
        
        public static void Bind(this VisualElement ve, object dataContext, bool forwardDataContext)
        {
            var bindable = ve as IBindable;
            if (bindable != null)
            {
                bindable.binding?.Release();
                bindable.binding = null;
            }

            var isBarrier = ve is IBindingBarrier;
            if (dataContext == null)
            {
                if (!isBarrier && forwardDataContext) ForwardBind(ve, dataContext);
                return;
            }
            if (bindable?.bindingPath != null)
            {
                var bindingPath = bindable.bindingPath;
                var startAt = 0;
                while (true)
                {
                    var match = bindingRegex.Match(bindingPath, startAt);
                    // if (match.Index != startAt)
                    // {
                    //     BindingDiagnostic.Error($"Error in binding path \'{bindingPath}\'");
                    //     break;
                    // }

                    if (!match.Success) break;
                    startAt = match.Index + match.Length;

                    var sourcePropertyPathText = match.Groups[3].Value;
                    var sourcePropertyPath = sourcePropertyPathText.Contains('.')
                        ? new PropertyPath(sourcePropertyPathText.Split('.'))
                        : new PropertyPath(sourcePropertyPathText);
                    var destPropertyPathText = match.Groups[1].Value;
                    var destPropertyPath = destPropertyPathText.Contains('.')
                        ? new PropertyPath(destPropertyPathText.Split('.'))
                        : new PropertyPath(destPropertyPathText);

                    var bindingType = match.Groups[2].Value;
                    try
                    {
                        switch (bindingType)
                        {
                            case "=":
                                bindable.Transfer(destPropertyPath, dataContext, sourcePropertyPath);
                                break;
                            case "+=":
                            {
                                var b = new Binding();
                                b.Disposables += bindable.Bind(destPropertyPath, dataContext, sourcePropertyPath);
                                bindable.binding = b;
                                break;
                            }
                            case "=+":
                            {
                                var b = new Binding();
                                b.Disposables += dataContext.Bind(sourcePropertyPath, bindable, destPropertyPath);
                                bindable.binding = b;
                                break;
                            }
                            case "+=+":
                            {
                                var b = new Binding();
                                b.Disposables += bindable.Bind(destPropertyPath, dataContext, sourcePropertyPath);
                                b.Disposables += dataContext.Bind(sourcePropertyPath, bindable, destPropertyPath);
                                bindable.binding = b;
                                break;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.Log(e);
                    }
                }
                if (startAt < bindingPath.Length)
                    BindingDiagnostic.Error($"Error in binding path \'{bindingPath}\'");
            }

            if (!isBarrier && forwardDataContext) ForwardBind(ve, dataContext);
        }

        private static void ForwardBind(VisualElement visualElement, object dataContext)
        {
            if (visualElement == null) return;
            for (int i = 0; i < visualElement.childCount; i++)
            {
                Bind(visualElement[i], dataContext, true);
            }
        }

        private class Binding : UnityEngine.UIElements.IBinding
        {
            public Disposables Disposables;
            
            public void PreUpdate()
            {
            }

            public void Update()
            {
            }

            public void Release()
            {
            }
        }
    }
}