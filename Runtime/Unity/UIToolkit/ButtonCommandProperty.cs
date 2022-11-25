using System;
using Abg.Properties;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class ButtonCommandProperty : IProperty<ICommand>
    {
        public ButtonCommandProperty(PropertyPath path)
        {
            Path = path;
        }

        public Type ContainerType => typeof(Button);

        public Type ValueType => typeof(ICommand);

        public PropertyPath Path { get; }

        public bool CanGet => true;

        public bool CanSet => true;

        public void Handle(IPropertyHandler handler)
        {
            handler.Handle(this);
        }

        public void GetValue(object container, out ICommand value)
        {
            value = ((Button)container).GetCommand();
        }

        public void SetValue(object container, in ICommand value)
        {
            ((Button)container).SetCommand(value);
        }
    }
}