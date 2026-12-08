using System;
using UnityEngine;

namespace Game.Runtime.Manager
{
    public enum ScreenTransitionStyle
    {
        Plain = 0,
        Escape = 1,
    }

    public struct ScreenTransitionRequest
    {
        public Action OnCovered;
        public ScreenTransitionStyle Style;
        public Vector3? FocusWorldPos;
        public bool RestoreGameplayInput;

        public static ScreenTransitionRequest Plain(Action onCovered, bool restoreGameplayInput = true) => new()
        {
            OnCovered = onCovered,
            Style = ScreenTransitionStyle.Plain,
            FocusWorldPos = null,
            RestoreGameplayInput = restoreGameplayInput,
        };

        public static ScreenTransitionRequest Escape(Action onCovered, Vector3 focusWorldPos) => new()
        {
            OnCovered = onCovered,
            Style = ScreenTransitionStyle.Escape,
            FocusWorldPos = focusWorldPos,
            RestoreGameplayInput = true,
        };
    }

    public class ScreenTransitionManager : MonoBehaviour
    {
        public event Action<ScreenTransitionRequest> OnTransitionRequested;

        public void Construct()
        {
        }

        public void Play(ScreenTransitionRequest request) => OnTransitionRequested?.Invoke(request);

        public void Play(Action onCovered) => Play(ScreenTransitionRequest.Plain(onCovered));
    }
}
