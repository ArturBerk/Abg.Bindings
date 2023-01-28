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

        public Type DataContextType
        {
            get => ((BindingBase)target).dataContextType;
            set
            {
                Undo.RecordObject(target, "Update DataContext type");
                ((BindingBase)target).dataContextType = value;
                serializedObject.Update();
                Repaint();
                OnTypeDataChanged(value);
            }
        }

        private class BindingEditorContextProviderWrapper : VisualElement, IBindingEditorContextProvider
        {
            private readonly IBindingEditorContextProvider listener;
            
            public Component[] Containers => listener.Containers;

            public Type DataContextType
            {
                get => listener.DataContextType;
                set => listener.DataContextType = value;
            }

            public BindingEditorContextProviderWrapper(IBindingEditorContextProvider listener)
            {
                this.listener = listener;
            }

            public void OnTypeDataChanged(Type type)
            {
                listener.OnTypeDataChanged(type);
            }
        }

        public void OnTypeDataChanged(Type type)
        {
            var binding = (BindingBase)target;
            ForwardDataContextType(binding, binding.dataContextType);
        }

        private void ForwardDataContextType(BindingBase bindingBase, TypeData dataContextType)
        {
            if (!bindingBase.ForwardDataContext) return;
            Transform bindingTransform = bindingBase.transform;
            for (int i = 0; i < bindingTransform.childCount; i++)
            {
                Transform child = bindingTransform.GetChild(i);
                var childBinding = child.GetComponent<BindingBase>();
                if (childBinding != null && (childBinding.dataContextPath.Elements == null
                                             || childBinding.dataContextPath.Elements.Length == 0))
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
        Type DataContextType { get; set; }
        void OnTypeDataChanged(Type type);
    }

    internal interface IDataContextTypeProvider
    {
        Type DataContextType { get; }
    }
}