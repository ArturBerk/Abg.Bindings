using UnityEngine.UIElements;

namespace Abg.Bindings
{
    public class ClickableElement : BindableElement
    {
        public new class UxmlFactory : UxmlFactory<ClickableElement, BindableElement.UxmlTraits>
        {
        }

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