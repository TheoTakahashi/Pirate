using Game.Runtime.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public class ScreenFadeView : MonoBehaviour
    {
        [SerializeField] CanvasGroup _group;
        [Tooltip("풀스크린 커버 Image. Escape 스타일일 때 이 Image에 아이리스 머티리얼을 물린다.")]
        [SerializeField] Image _coverImage;
        [Tooltip("Escape 아이리스 셰이더 머티리얼(UI/EscapeTransition). 비어 있으면 Escape도 Plain 페이드로 폴백.")]
        [SerializeField] Material _escapeMaterial;
        [Tooltip("화면을 덮는 데 걸리는 시간(초).")]
        [SerializeField] float _fadeOutDuration = 0.25f;
        [Tooltip("완전히 덮인 채 유지하는 시간(초). 이 사이에 씬 스왑이 일어난다.")]
        [SerializeField] float _holdDuration = 0.05f;
        [Tooltip("덮인 순간 콜백을 실행한 뒤, 걷어내기 전까지 기다리는 시간(초).")]
        [SerializeField] float _revealDelay = 1f;
        [Tooltip("화면을 다시 걷어내는 시간(초).")]
        [SerializeField] float _fadeInDuration = 0.3f;

        Material _escapeInstance;
        static readonly int ProgressId = Shader.PropertyToID("_Progress");
        static readonly int CenterId = Shader.PropertyToID("_Center");
        static readonly int AspectId = Shader.PropertyToID("_Aspect");

        public CanvasGroup Group => _group;
        public float FadeOutDuration => _fadeOutDuration;
        public float HoldDuration => _holdDuration;
        public float RevealDelay => _revealDelay;
        public float FadeInDuration => _fadeInDuration;

        public bool EscapeSupported => _escapeMaterial != null && _coverImage != null;

        public void Construct()
        {
            _group.alpha = 0f;
            SetBlocking(false);
            if (EscapeSupported)
                _escapeInstance = new Material(_escapeMaterial);
        }

        public void SetStyle(ScreenTransitionStyle style)
        {
            if (style == ScreenTransitionStyle.Escape && EscapeSupported)
            {
                _coverImage.material = _escapeInstance;
                _escapeInstance.SetFloat(ProgressId, 0f);
                _group.alpha = 1f;
            }
            else
            {
                if (_coverImage != null)
                    _coverImage.material = null;
            }
        }

        public void SetEscapeProgress(float progress)
        {
            if (_escapeInstance != null)
                _escapeInstance.SetFloat(ProgressId, progress);
        }

        public void SetEscapeFocus(Vector2 centerUv, float aspect)
        {
            if (_escapeInstance == null)
                return;
            _escapeInstance.SetVector(CenterId, new Vector4(centerUv.x, centerUv.y, 0f, 0f));
            _escapeInstance.SetFloat(AspectId, aspect);
        }

        public void SetBlocking(bool blocking)
        {
            _group.blocksRaycasts = blocking;
            _group.interactable = blocking;
        }
    }
}
