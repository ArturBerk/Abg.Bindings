using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

[assembly: UxmlNamespacePrefix("Abg.Bindings", "abg")]

namespace Abg.Bindings
{
    [CustomEditor(typeof(BindingBase), true)]
    internal class BindingEditor : Editor, IDataContextTypeProvider, IBindingEditorContextProvider
    {
        public Component Container { get; private set; }

        private void OnEnable()
        {
            Container = target as Component;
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
            get => BindingTypeResolver.Resolve((BindingBase)target);
            set
            {
                Undo.RecordObject(target, "Update DataContext type");
                ((BindingBase)target).dataContextType = value;
                serializedObject.Update();
                Repaint();
            }
        }

        private class BindingEditorContextProviderWrapper : VisualElement, IBindingEditorContextProvider
        {
            private readonly IBindingEditorContextProvider listener;

            public Component Container => listener.Container;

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
            Repaint();
        }
    }

    internal interface IBindingEditorContextProvider
    {
        Component Container { get; }
        Type DataContextType { get; set; }
        void OnTypeDataChanged(Type type);
    }

    internal interface IDataContextTypeProvider
    {
        Type DataContextType { get; }
    }
}