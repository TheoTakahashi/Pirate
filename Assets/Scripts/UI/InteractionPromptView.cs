using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    public class InteractionPromptView : MonoBehaviour, IDisposable
    {
        [SerializeField] RectTransform _moveTarget;
        [SerializeField] CanvasGroup _group;
        [SerializeField] RectTransform _content;
        [SerializeField] float _heightOffset = 1.5f;
        [SerializeField] float _inDuration = 0.2f;
        [SerializeField] float _outDuration = 0.12f;

        Tween _tween;

        public bool IsShown { get; private set; }

        public void Construct()
        {
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;
            _moveTarget.gameObject.SetActive(false);
        }

        public void ShowAt(Vector3 targetWorldPos, Quaternion cameraRotation)
        {
            _moveTarget.position = targetWorldPos + Vector3.up * _heightOffset;
            _moveTarget.rotation = cameraRotation;

            if (IsShown)
                return;
            IsShown = true;

            _moveTarget.gameObject.SetActive(true);
            _tween?.Kill();
            _content.localScale = Vector3.one * 0.6f;
            _tween = DOTween.Sequence()
                .Append(_content.DOScale(1f, _inDuration).SetEase(Ease.OutBack))
                .Join(_group.DOFade(1f, _inDuration).SetEase(Ease.OutQuad));
        }

        public void Hide()
        {
            if (!IsShown)
                return;
            IsShown = false;

            _tween?.Kill();
            _tween = DOTween.Sequence()
                .Append(_content.DOScale(0.6f, _outDuration).SetEase(Ease.InQuad))
                .Join(_group.DOFade(0f, _outDuration).SetEase(Ease.InQuad))
                .OnComplete(() => _moveTarget.gameObject.SetActive(false));
        }

        public void FaceCamera(Quaternion cameraRotation) => _moveTarget.rotation = cameraRotation;

        public void Dispose() => _tween?.Kill();
    }
}
