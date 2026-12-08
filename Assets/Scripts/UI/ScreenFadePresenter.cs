using System;
using Cysharp.Threading.Tasks;
using Game.Runtime.Manager;
using UnityEngine;

namespace Game.UI
{
    public class ScreenFadePresenter : IDisposable
    {
        readonly ScreenFadeView _view;
        readonly ScreenTransitionManager _transition;
        readonly InputManager _input;
        int _fadeGeneration;
        bool _blocking;
        bool _restoreGameplayInputOnEnd = true;

        public ScreenFadePresenter(ScreenFadeView view, ScreenTransitionManager transition, InputManager input)
        {
            _view = view;
            _transition = transition;
            _input = input;
            _view.Construct();
            _transition.OnTransitionRequested += OnTransitionRequested;
        }

        void OnTransitionRequested(ScreenTransitionRequest request) => TransitionAsync(request).Forget();

        async UniTask TransitionAsync(ScreenTransitionRequest request)
        {
            var escape = request.Style == ScreenTransitionStyle.Escape && _view.EscapeSupported;
            _view.SetStyle(request.Style);
            if (escape)
                _view.SetEscapeFocus(ResolveFocusUv(request.FocusWorldPos), ScreenAspect());

            _restoreGameplayInputOnEnd = request.RestoreGameplayInput;
            BeginBlock();
            try
            {
                await CoverToAsync(1f, _view.FadeOutDuration, escape);
                if (_view.HoldDuration > 0f)
                    await UniTask.Delay(TimeSpan.FromSeconds(_view.HoldDuration), ignoreTimeScale: true);
                request.OnCovered?.Invoke();
                if (_view.RevealDelay > 0f)
                    await UniTask.Delay(TimeSpan.FromSeconds(_view.RevealDelay), ignoreTimeScale: true);
                await CoverToAsync(0f, _view.FadeInDuration, escape);
            }
            finally
            {
                EndBlock();
                _restoreGameplayInputOnEnd = true;
                if (escape)
                {
                    _view.SetStyle(ScreenTransitionStyle.Plain);
                    _view.Group.alpha = 0f;
                }
            }
        }

        UniTask CoverToAsync(float target, float duration, bool escape)
        {
            if (escape)
            {
                var from = target >= 0.5f ? 0f : 1f;
                return AnimateAsync(from, target, duration, _view.SetEscapeProgress);
            }
            return AnimateAsync(_view.Group.alpha, target, duration, a => _view.Group.alpha = a);
        }

        static float ScreenAspect() => Screen.height > 0 ? (float)Screen.width / Screen.height : 1.7777778f;

        static Vector2 ResolveFocusUv(Vector3? focusWorldPos)
        {
            var cam = Camera.main;
            if (focusWorldPos == null || cam == null)
                return new Vector2(0.5f, 0.5f);
            var vp = cam.WorldToViewportPoint(focusWorldPos.Value);
            return new Vector2(Mathf.Clamp01(vp.x), Mathf.Clamp01(vp.y));
        }

        void BeginBlock()
        {
            if (_blocking)
                return;
            _blocking = true;
            _view.SetBlocking(true);
            _input.SetGameplayInputEnabled(false);
        }

        void EndBlock()
        {
            if (!_blocking)
                return;
            _view.SetBlocking(false);
            if (_restoreGameplayInputOnEnd)
                _input.SetGameplayInputEnabled(true);
            _blocking = false;
        }

        async UniTask AnimateAsync(float from, float to, float duration, Action<float> apply)
        {
            var gen = ++_fadeGeneration;

            if (duration <= 0f)
            {
                apply(to);
                return;
            }

            var elapsed = 0f;
            apply(from);
            while (elapsed < duration)
            {
                if (gen != _fadeGeneration)
                    return;
                elapsed += Time.unscaledDeltaTime;
                apply(Mathf.Lerp(from, to, elapsed / duration));
                await UniTask.Yield(PlayerLoopTiming.Update);
            }

            if (gen == _fadeGeneration)
                apply(to);
        }

        public void Dispose()
        {
            _fadeGeneration++;
            _transition.OnTransitionRequested -= OnTransitionRequested;
            EndBlock();
        }
    }
}
