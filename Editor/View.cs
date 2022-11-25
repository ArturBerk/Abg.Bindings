using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal abstract class View<TPresenter> : VisualElement
    {
        private TPresenter presenter;

        public TPresenter Presenter
        {
            get => presenter;
            set
            {
                if (presenter != null) OnPresenterDetached(presenter);
                presenter = value;
                OnPresenterAttached(presenter);
            }
        }

        protected virtual void OnPresenterDetached(TPresenter presenter) {}
        protected abstract void OnPresenterAttached(TPresenter presenter);
    }
}