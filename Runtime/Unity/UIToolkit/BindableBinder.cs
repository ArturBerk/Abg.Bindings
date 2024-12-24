using System;
using System.Text.RegularExpressions;
using Abg.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public static class BindableBinder
    {
        private static Regex bindingRegex =
            new Regex(@"\s*([\w\.]*)\s*(\+=\+|\+=|=\+|=)\s*([\w\.]*)\s*(\((.+)\)){0,1},{0,1}");

        private static Regex bindingParameterRegex = new Regex(@"\s*([\w\.]*)\s*\=([^,]+),{0,1}");


        public static void Unbind(this VisualElement ve, bool forward)
        {
            var bindable = ve as IBindable;
            if (bindable != null)
            {
                bindable.binding?.Release();
                bindable.binding = null;
            }

            if (ve is IBindingBarrier be)
            {
                be.Unbind();
                return;
            }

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
                var parser = new BindingParser(bindingPath);
                var disposables = new Disposables();
                var bindingCount = 0;
                while (parser.TryParse(out var bindingDefinition))
                {
                    try
                    {
                        switch (bindingDefinition.BindingType)
                        {
                            case "=":
                                bindable.Transfer(bindingDefinition.DestinationPath, dataContext, 
                                    bindingDefinition.SourcePath, bindingDefinition.Parameters);
                                break;
                            case "+=":
                            {
                                disposables += bindable.Bind(bindingDefinition.DestinationPath, dataContext, 
                                    bindingDefinition.SourcePath, bindingDefinition.Parameters);
                                bindingCount += 1;
                                break;
                            }
                            case "=+":
                            {
                                disposables += dataContext.Bind(bindingDefinition.SourcePath, bindable, 
                                    bindingDefinition.DestinationPath, bindingDefinition.Parameters);
                                bindingCount += 1;
                                break;
                            }
                            case "+=+":
                            {
                                disposables += bindable.Bind(bindingDefinition.DestinationPath, dataContext, 
                                    bindingDefinition.SourcePath, bindingDefinition.Parameters);
                                disposables += dataContext.Bind(bindingDefinition.SourcePath, bindable, 
                                    bindingDefinition.DestinationPath, bindingDefinition.Parameters);
                                bindingCount += 2;
                                break;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.Log(e);
                    }
                }

                if (!parser.IsEnd)
                    BindingDiagnostic.Error($"Error in binding path \'{bindingPath}\'");
                
                // var startAt = 0;
                // while (true)
                // {
                //     var match = bindingRegex.Match(bindingPath, startAt);
                //     // if (match.Index != startAt)
                //     // {
                //     //     BindingDiagnostic.Error($"Error in binding path \'{bindingPath}\'");
                //     //     break;
                //     // }
                //
                //     if (!match.Success) break;
                //     startAt = match.Index + match.Length;
                //
                //     var sourcePropertyPathText = match.Groups[3].Value;
                //     var sourcePropertyPath = sourcePropertyPathText.Contains('.')
                //         ? new PropertyPath(sourcePropertyPathText.Split('.'))
                //         : new PropertyPath(sourcePropertyPathText);
                //     var destPropertyPathText = match.Groups[1].Value;
                //     var destPropertyPath = destPropertyPathText.Contains('.')
                //         ? new PropertyPath(destPropertyPathText.Split('.'))
                //         : new PropertyPath(destPropertyPathText);
                //     var bindingParameters = default(BindingParameters);
                //     if (match.Groups[4].Success)
                //     {
                //         var parametersString = match.Groups[5].Value;
                //         var startAtParameter = 0;
                //         while (true)
                //         {
                //             var matchParameter = bindingRegex.Match(parametersString, startAtParameter);
                //             if (!matchParameter.Success) break;
                //             startAtParameter = matchParameter.Index + matchParameter.Length;
                //
                //             var parameterName = matchParameter.Groups[1].Value;
                //             var parameterValue = matchParameter.Groups[2].Value;
                //             
                //             bindingParameters.Set(parameterName, parameterValue);
                //         }
                //             
                //         if (startAtParameter < parametersString.Length)
                //             BindingDiagnostic.Error($"Error in binding parameters \'{bindingPath}\'");
                //     }
                //
                //     var bindingType = match.Groups[2].Value;
                //     try
                //     {
                //         switch (bindingType)
                //         {
                //             case "=":
                //                 bindable.Transfer(destPropertyPath, dataContext, sourcePropertyPath, bindingParameters);
                //                 break;
                //             case "+=":
                //             {
                //                 disposables += bindable.Bind(destPropertyPath, dataContext, sourcePropertyPath,
                //                     bindingParameters);
                //                 bindingCount += 1;
                //                 break;
                //             }
                //             case "=+":
                //             {
                //                 disposables += dataContext.Bind(sourcePropertyPath, bindable, destPropertyPath,
                //                     bindingParameters);
                //                 bindingCount += 1;
                //                 break;
                //             }
                //             case "+=+":
                //             {
                //                 disposables += bindable.Bind(destPropertyPath, dataContext, sourcePropertyPath,
                //                     bindingParameters);
                //                 disposables += dataContext.Bind(sourcePropertyPath, bindable, destPropertyPath,
                //                     bindingParameters);
                //                 bindingCount += 2;
                //                 break;
                //             }
                //         }
                //     }
                //     catch (Exception e)
                //     {
                //         Debug.Log(e);
                //     }
                // }

                if (bindingCount > 0)
                {
                    bindable.binding = new Binding(disposables);
                }

                // if (startAt < bindingPath.Length)
                //     BindingDiagnostic.Error($"Error in binding path \'{bindingPath}\'");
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
            private Disposables disposables;

            public Binding(Disposables disposables)
            {
                this.disposables = disposables;
            }

            public void PreUpdate()
            {
            }

            public void Update()
            {
            }

            public void Release()
            {
                disposables.Dispose();
            }
        }
    }
}