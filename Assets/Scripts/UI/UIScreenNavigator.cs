using System.Collections.Generic;

namespace Game.UI
{
    public sealed class UIScreenNavigator
    {
        readonly List<IUIScreen> _stack = new();
        IUIScreen _current;

        public bool CanGoBack => _stack.Count > 0;

        public void Push(IUIScreen screen)
        {
            if (_current != null)
            {
                _current.Exit();
                _stack.Add(_current);
            }

            _current = screen;
            _current.Enter();
        }

        public bool TryPop()
        {
            if (_stack.Count == 0)
                return false;

            _current?.Exit();
            _current = _stack[^1];
            _stack.RemoveAt(_stack.Count - 1);
            _current.Enter();
            return true;
        }

        public void ReplaceRoot(IUIScreen screen)
        {
            _current?.Exit();
            _stack.Clear();
            _current = screen;
            _current.Enter();
        }
    }
}
