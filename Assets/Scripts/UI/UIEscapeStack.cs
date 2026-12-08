using System;
using System.Collections.Generic;

namespace Game.UI
{
    public class UIEscapeStack
    {
        readonly List<Action> _stack = new();

        public void Push(Action closeAction) => _stack.Add(closeAction);

        public void Remove(Action closeAction) => _stack.Remove(closeAction);

        public void Clear() => _stack.Clear();

        public bool TryPop()
        {
            if (_stack.Count == 0)
                return false;

            var action = _stack[^1];
            _stack.RemoveAt(_stack.Count - 1);
            action();
            return true;
        }
    }
}
