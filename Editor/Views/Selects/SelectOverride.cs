using System;
using System.Collections.Generic;
using System.Reflection;
using Abg.Properties;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Abg.Bindings
{
    internal class SelectDataContextType : PopupWindowContent
    {
        private readonly SearchField searchField;
        private readonly TreeView<int> treeView;

        bool m_ShouldClose;

        public float Width { get; set; }

        public SelectDataContextType(Action<Type> flowletTypeSelected)
        {
            var types = TypeCache.GetTypesWithAttribute<BindingTargetAttribute>();

            searchField = new SearchField();
            treeView = new DataContextTypesTreeView(types, flowletTypeSelected);
        }

        public override void OnGUI(Rect rect)
        {
            // Escape closes the window
            if (m_ShouldClose || Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                GUIUtility.hotControl = 0;
                editorWindow.Close();
                GUIUtility.ExitGUI();
            }

            const int border = 4;
            const int topPadding = 12;
            const int searchHeight = 20;
            const int remainTop = topPadding + searchHeight + border;
            var searchRect = new Rect(border, topPadding, rect.width - border * 2, searchHeight);
            var remainingRect = new Rect(border, topPadding + searchHeight + border, rect.width - border * 2,
                rect.height - remainTop - border);

            treeView.searchString = searchField.OnGUI(searchRect, treeView.searchString);
            treeView.OnGUI(remainingRect);

            if (treeView.HasSelection())
                ForceClose();
        }

        public override Vector2 GetWindowSize()
        {
            var result = base.GetWindowSize();
            result.x = Width;
            return result;
        }

        public override void OnOpen()
        {
            searchField.SetFocus();
            base.OnOpen();
        }

        public void ForceClose() => m_ShouldClose = true;
    }

    internal class DataContextTypesTreeViewItem : TreeViewItem<int>
    {
        public Type Type { get; set; }

        public DataContextTypesTreeViewItem(Type property, string displayName, int id, int depth) :
            base(id, depth)
        {
            Type = property;
            this.displayName = displayName;
        }
    }

    internal class DataContextTypesTreeView : TreeView<int>
    {
        private readonly TypeCache.TypeCollection overrides;
        protected readonly Action<Type> selectionHandler;

        public TreeViewItem<int> Root { get; private set; }

        public DataContextTypesTreeView(TypeCache.TypeCollection overrides,
            Action<Type> selectionHandler) : base(new TreeViewState<int>())
        {
            this.overrides = overrides;
            this.selectionHandler = selectionHandler;
            Reload();
        }

        protected override bool CanMultiSelect(TreeViewItem<int> item) => false;

        // internal protected virtual ReadOnlyCollection<StringTableCollection> GetStringTableCollections() => LocalizationEditorSettings.GetStringTableCollections();
        // internal protected virtual ReadOnlyCollection<AssetTableCollection> GetAssetTableCollections() => LocalizationEditorSettings.GetAssetTableCollections();

        protected override TreeViewItem<int> BuildRoot()
        {
            Root = new TreeViewItem<int>(-1, -1);
            var id = 1;

            Root.AddChild(new TreeViewItem<int>(id++, 0, "None"));

            // var groups = new (TreeViewItem, string, Type)[overrides.Count];
            var groupItems = new Dictionary<string, TreeViewItem<int>>();
            for (var index = 0; index < overrides.Count; index++)
            {
                var o = overrides[index];
                var a = o.GetCustomAttribute<BindingTargetAttribute>();
                if (a.Path == null)
                {
                    var t = new DataContextTypesTreeViewItem(o, o.Name, id++, 0);
                    Root.AddChild(t);
                    continue;
                }

                var split = a.Path.Split('/');
                var group = default(TreeViewItem<int>);
                for (int i = 0; i < split.Length; i++)
                {
                    if (groupItems.TryGetValue(split[i], out var currentGroup))
                    {
                        group = currentGroup;
                        continue;
                    }

                    var newGroup = new TreeViewItem<int>(id++, 0, split[i]);
                    groupItems.Add(split[i], newGroup);
                    if (group != null)
                        group.AddChild(newGroup);
                    else
                        Root.AddChild(newGroup);
                    group = newGroup;
                }

                var t1 = new DataContextTypesTreeViewItem(o, o.Name, id++, 0);
                if (group != null)
                    group.AddChild(t1);
                else
                    Root.AddChild(t1);
            }

            // foreach (var group in groups)
            // {
            //     var t = new DataContextTypesTreeViewItem(group.Item3, group.Item2, id++, 0);
            //
            //     if (group.Item1 != null)
            //         group.Item1.AddChild(t);
            //     else
            //         Root.AddChild(t);
            // }

            SetupDepthsFromParentsAndChildren(Root);

            return Root;
        }

        protected override void SelectionChanged(IList<int> selectedIds)
        {
            if (selectedIds.Count == 0)
                return;

            var selected = FindItem(selectedIds[0], rootItem);
            if (selected is DataContextTypesTreeViewItem keyNode)
            {
                selectionHandler(keyNode.Type);
                return;
            }

            // Toggle the foldout
            if (selected.hasChildren)
            {
                SetExpanded(selected.id, !IsExpanded(selected.id));
                return;
            }

            selectionHandler(null);
            return;

            // Ignore Table selections. We just care about table entries.
            // SetSelection(new int[] {});
        }
    }
}