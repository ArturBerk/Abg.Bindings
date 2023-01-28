using System;
using System.Linq;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal class TextEditManipulator : Manipulator
    {
        private ManipulatorActivationFilter filter;
        private readonly Func<string> getter;
        private readonly Action<string> setter;

        public TextEditManipulator(ManipulatorActivationFilter filter, Func<string> getter, Action<string> setter)
        {
            this.filter = filter;
            this.getter = getter;
            this.setter = setter;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<MouseDownEvent>(OnMouseDown);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
        }

        private void OnMouseDown(MouseDownEvent evt)
        {
            if (!filter.Matches(evt)) return;

            var editField = new TextField
            {
                value = getter(),
                style =
                {
                    position = Position.Absolute,
                    left = 0,
                    right = 0,
                    top = new StyleLength(StyleKeyword.Auto),
                    bottom = new StyleLength(StyleKeyword.Auto)
                },
                isDelayed = true
            };

            target.Add(editField);
            editField.RegisterCallback<ChangeEvent<string>>(e =>
            {
                setter(e.newValue);
                target.Remove(editField);
            });
            editField.RegisterCallback<FocusOutEvent>(e =>
            {
                target.schedule.Execute(() =>
                {
                    if (ReferenceEquals(editField.parent, target))
                        target.Remove(editField);
                });
            });
            editField.Q("unity-text-input").Focus();

            evt.PreventDefault();
            evt.StopPropagation();
        }
    }
}