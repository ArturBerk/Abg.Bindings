using System;
using Abg.Properties;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Abg.Bindings
{
    [Serializable]
    public class BindingDefinition
    {
        [SerializeField] public Object Target;
        [SerializeField] public BindingPropertyPath SourcePropertyPath;
        [SerializeField] public BindingPropertyPath DestPropertyPath;
        [SerializeField] public BindingDirection Direction = BindingDirection.ToDestination;
        [SerializeField] public bool OneTime;
        [SerializeReference] public IValueConverter Converter;
    }

    [Serializable]
    public struct BindingPropertyPath
    {
        public string[] Elements;
    }

    [Serializable]
    public class BindingContainer
    {
        [SerializeField] private BindingDefinition[] bindingDefinitions;
        private Disposables bindings;

        public BindingDefinition[] BindingDefinitions
        {
            get => bindingDefinitions ?? Array.Empty<BindingDefinition>();
            set => bindingDefinitions = value;
        }

        public void UnbindProperties()
        {
            bindings.Dispose();
            bindings = default;
        }

        public void BindProperties(object container, object dataContext)
        {
            UnbindProperties();
            if (dataContext == null) return;

            foreach (BindingDefinition bindingDefinition in bindingDefinitions)
            {
                var source = dataContext;
                var target = bindingDefinition.Target;
                if (target == null && container is Object o) target = o;
                if (target == null) continue;

                var parameters = default(BindingParameters);
                if (bindingDefinition.Converter != null) parameters.Converter = bindingDefinition.Converter;

                try
                {
                    if ((bindingDefinition.Direction & BindingDirection.ToDestination) > 0)
                    {
                        if (bindingDefinition.OneTime)
                        {
                            target.Transfer(new PropertyPath(bindingDefinition.DestPropertyPath.Elements),
                                source, new PropertyPath(bindingDefinition.SourcePropertyPath.Elements), parameters);
                        }
                        else
                        {
                            bindings += target.Bind(new PropertyPath(bindingDefinition.DestPropertyPath.Elements),
                                source, new PropertyPath(bindingDefinition.SourcePropertyPath.Elements), parameters);
                        }
                    }

                    if ((bindingDefinition.Direction & BindingDirection.ToSource) > 0)
                    {
                        if (bindingDefinition.OneTime)
                        {
                            source.Transfer(new PropertyPath(bindingDefinition.SourcePropertyPath.Elements),
                                target, new PropertyPath(bindingDefinition.DestPropertyPath.Elements), parameters);
                        }
                        else
                        {
                            bindings += source.Bind(new PropertyPath(bindingDefinition.SourcePropertyPath.Elements),
                                target, new PropertyPath(bindingDefinition.DestPropertyPath.Elements), parameters);
                        }
                    }
                } 
                catch (BindingException e)
                {
                    BindingDiagnostic.Error($"Error while binding DataContext \'{source}\' to Target \'{target}\': " + e.Message, target);
                }
                catch (Exception e)
                {
                    BindingDiagnostic.Exception(e, context: target);
                }
            }
        }
    }
}