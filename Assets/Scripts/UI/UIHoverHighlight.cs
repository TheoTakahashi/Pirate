using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    public class UIHoverHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] CanvasGroup _highlight;
        [SerializeField] TMP_Text _label;
        [SerializeField] Color _normalColor = new(0.663f, 0.69f, 0.722f, 1f);
        [SerializeField] Color _hoverColor = new(0.886f, 0.906f, 0.929f, 1f);
        [SerializeField] float _duration = 0.1f;

        Sequence _sequence;

        public void OnPointerEnter(PointerEventData eventData) => TweenTo(1f, _hoverColor);

        public void OnPointerExit(PointerEventData eventData) => TweenTo(0f, _normalColor);

        void TweenTo(float alpha, Color labelColor)
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence()
                .Join(_highlight.DOFade(alpha, _duration))
                .Join(_label.DOColor(labelColor, _duration))
                .SetEase(Ease.OutQuad)
                .SetUpdate(true);
        }

        void OnDisable()
        {
            _sequence?.Kill();
            _highlight.alpha = 0f;
            _label.color = _normalColor;
        }
    }
}
