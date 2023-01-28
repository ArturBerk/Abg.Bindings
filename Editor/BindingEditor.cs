using System;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

[assembly: UxmlNamespacePrefix("Abg.Bindings", "abg")]

namespace Abg.Bindings
{
    [CustomEditor(typeof(BindingBase), true)]
    internal class BindingEditorContextProvider : Editor, IDataContextTypeProvider, IBindingEditorContextProvider
    {
        public Component[] Containers { get; private set; }

        private void OnEnable()
        {
            Containers = targets.OfType<Component>().ToArray();
        }

        public override VisualElement CreateInspectorGUI()
        {
            var root = new BindingEditorContextProviderWrapper(this);
            
            var property = serializedObject.GetIterator();
            property.NextVisible(true);
            do
            {
                if (property.name == "container" || property.name == "bindings") continue;
                root.Add(new PropertyField(property));
            } while (property.NextVisible(false));

            var bindingsProperty = serializedObject
                .FindProperty("bindings")
                .FindPropertyRelative("bindingDefinitions");
            
            root.Add(new PropertyField(bindingsProperty, null));
            
            // var bindingRoot = (BindingBase)target;
            // root.Add(new BindingContainerSimpleView
            // {
            //     Presenter = new BindingContainerSimplePresenter(bindingRoot.bindings, target, this)
            // });

            return root;
        }

        public Type DataContextType => ((BindingBase)target).dataContextType;

        private class BindingEditorContextProviderWrapper : VisualElement, IBindingEditorContextProvider
        {
            private readonly IBindingEditorContextProvider listener;
            
            public Component[] Containers => listener.Containers;

            public Type DataContextType => listener.DataContextType;

            public BindingEditorContextProviderWrapper(IBindingEditorContextProvider listener)
            {
                this.listener = listener;
            }

            public void OnTypeDataChanged(string property)
            {
                listener.OnTypeDataChanged(property);
            }
        }

        public void OnTypeDataChanged(string property)
        {
            var binding = (BindingBase)target;
            ForwardDataContextType(binding, binding.dataContextType);
        }

        private void ForwardDataContextType(BindingBase bindingBase, TypeData dataContextType)
        {
            if (!bindingBase.ForwardDataContext || (bindingBase.dataContextPath != null && bindingBase.dataContextPath.Length > 0)) return;
            Transform bindingTransform = bindingBase.transform;
            for (int i = 0; i < bindingTransform.childCount; i++)
            {
                Transform child = bindingTransform.GetChild(i);
                var childBinding = child.GetComponent<BindingBase>();
                if (childBinding != null)
                {
                    Undo.RecordObject(childBinding, "Set DataContext type");
                    childBinding.dataContextType = dataContextType;
                    ForwardDataContextType(childBinding, dataContextType);
                }
            }
        }
    }

    internal interface IBindingEditorContextProvider
    {
        Component[] Containers { get; }
        Type DataContextType { get; }
        void OnTypeDataChanged(string property);
    }

    internal interface IDataContextTypeProvider
    {
        Type DataContextType { get; }
    }
}