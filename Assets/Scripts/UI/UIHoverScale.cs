using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    public class UIHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] Transform _target;
        [SerializeField] float _hoverScale = 1.15f;
        [SerializeField] float _duration = 0.2f;
        [SerializeField] Ease _ease = Ease.OutBack;

        Vector3 _baseScale;
        bool _cached;
        Tween _tween;

        public void OnPointerEnter(PointerEventData eventData)
        {
            CacheBaseScale();
            ScaleTo(_baseScale * _hoverScale);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            CacheBaseScale();
            ScaleTo(_baseScale);
        }

        void CacheBaseScale()
        {
            if (_cached)
                return;
            _baseScale = _target.localScale;
            _cached = true;
        }

        void ScaleTo(Vector3 target)
        {
            _tween?.Kill();
            _tween = _target.DOScale(target, _duration).SetEase(_ease).SetUpdate(true);
        }

        void OnDisable()
        {
            _tween?.Kill();
            if (!_cached)
                return;
            _target.localScale = _baseScale;
            _cached = false;
        }
    }
}
