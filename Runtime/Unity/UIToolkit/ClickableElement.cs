using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UxmlElement]
    public partial class ClickableElement : BindableElement
    {
        private Clickable clickable;

        internal Clickable Clickable
        {
            get => clickable;
            set
            {
                if (this.clickable != null && this.clickable.target == this)
                    this.RemoveManipulator(this.clickable);
                this.clickable = value;
                if (this.clickable == null)
                    return;
                this.AddManipulator(this.clickable);
            }
        }
    }
}