using System;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class ContextMenuManipulator<T> : Manipulator where T : VisualElement
    {
        private ManipulatorActivationFilter filter;
        private readonly Action<T, DropdownMenu> menuBuilder;

        public ContextMenuManipulator(ManipulatorActivationFilter filter, Action<T, DropdownMenu> menuBuilder)
        {
            this.filter = filter;
            this.menuBuilder = menuBuilder;
        } 

        public ContextMenuManipulator(Action<T, DropdownMenu> menuBuilder) : this(
            new ManipulatorActivationFilter { button = MouseButton.RightMouse }, menuBuilder)
        {
        }

        protected override void RegisterCallbacksOnTarget()
        {
            if (!(target is T)) throw new NotSupportedException();
            target.RegisterCallback<MouseDownEvent>(OnMouseDown);
            target.RegisterCallback<ContextualMenuPopulateEvent>(OnContextMenuPopulate); 
        }

        private void OnContextMenuPopulate(ContextualMenuPopulateEvent evt)
        {
            menuBuilder((T)evt.target, evt.menu);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.RegisterCallback<MouseDownEvent>(OnMouseDown);
        }

        private void OnMouseDown(MouseDownEvent evt)
        {
            if (!filter.Matches(evt)) return;
            target.panel.contextualMenuManager.DisplayMenu(evt, target);
            evt.PreventDefault();
            evt.StopPropagation();
        }
    }
}