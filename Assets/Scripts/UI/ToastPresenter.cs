using System;

namespace Game.UI
{
    public class ToastPresenter : IDisposable
    {
        readonly ToastView _view;

        public ToastPresenter(ToastView view)
        {
            _view = view;
            _view.Construct();
        }

        public void Show(string message) => _view.Show(message);

        public void Dispose() => _view.Dispose();
    }
}
