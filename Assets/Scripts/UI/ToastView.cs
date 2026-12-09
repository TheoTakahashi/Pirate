using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    public class ToastView : MonoBehaviour, IDisposable
    {
        [SerializeField] CanvasGroup _group;
        [SerializeField] RectTransform _content;
        [SerializeField] TMP_Text _label;

        [Header("Timing")]
        [SerializeField] float _inDuration = 0.45f;
        [SerializeField] float _holdDuration = 1.6f;
        [SerializeField] float _outDuration = 0.35f;

        [Header("Motion")]
        [SerializeField] float _slideDistance = 60f;
        [SerializeField] float _swayAngle = 6f;
        [SerializeField] float _swayHalfCycle = 0.35f;

        readonly Queue<string> _pending = new();
        Sequence _sequence;
        Tween _swayTween;
        Vector2 _baseAnchoredPos;
        bool _playing;

        public void Construct()
        {
            _baseAnchoredPos = _content.anchoredPosition;
            _group.blocksRaycasts = false;
            _group.interactable = false;
            _group.alpha = 0f;
            _content.gameObject.SetActive(false);
        }

        public void Show(string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            _pending.Enqueue(message);
            if (!_playing)
                PlayNext();
        }

        void PlayNext()
        {
            if (_pending.Count == 0)
            {
                _playing = false;
                _content.gameObject.SetActive(false);
                return;
            }

            _playing = true;
            _label.text = _pending.Dequeue();

            _content.gameObject.SetActive(true);
            _content.anchoredPosition = _baseAnchoredPos + Vector2.up * _slideDistance;
            _content.localScale = Vector3.one * 0.7f;
            _content.localRotation = Quaternion.Euler(0f, 0f, _swayAngle);
            _group.alpha = 0f;

            _sequence?.Kill();
            _sequence = DOTween.Sequence().SetUpdate(true);

            _sequence.Append(_content.DOAnchorPos(_baseAnchoredPos, _inDuration).SetEase(Ease.OutBack));
            _sequence.Join(_content.DOScale(1f, _inDuration).SetEase(Ease.OutBack));
            _sequence.Join(_group.DOFade(1f, _inDuration * 0.6f).SetEase(Ease.OutQuad));
            _sequence.AppendCallback(StartSway);

            _sequence.AppendInterval(_holdDuration);
            _sequence.AppendCallback(StopSway);

            _sequence.Append(_content.DOAnchorPos(_baseAnchoredPos + Vector2.up * _slideDistance, _outDuration).SetEase(Ease.InBack));
            _sequence.Join(_group.DOFade(0f, _outDuration).SetEase(Ease.InQuad));
            _sequence.Join(_content.DOLocalRotate(Vector3.zero, _outDuration).SetEase(Ease.OutQuad));
            _sequence.OnComplete(PlayNext);
        }

        void StartSway()
        {
            _swayTween?.Kill();
            _content.localRotation = Quaternion.Euler(0f, 0f, _swayAngle);
            _swayTween = _content
                .DOLocalRotate(new Vector3(0f, 0f, -_swayAngle), _swayHalfCycle)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        void StopSway() => _swayTween?.Kill();

        public void Dispose()
        {
            _sequence?.Kill();
            _swayTween?.Kill();
            _pending.Clear();
            _playing = false;
        }
    }
}
