using System;
using Game.Runtime.Core;
using Game.Runtime.Interaction;
using Game.Runtime.Manager;
using R3;
using UnityEngine;

namespace Game.UI
{
    public class InteractionPromptPresenter : IUpdatable, IDisposable
    {
        readonly InteractionPromptView _view;
        readonly Transform _cameraTransform;
        readonly IDisposable _dispose;

        public UpdateOrder UpdateOrder => UpdateOrder.Late;

        public InteractionPromptPresenter(
            InteractionPromptView view,
            InteractionSystem interaction,
            UpdateManager update,
            Transform cameraTransform)
        {
            _view = view;
            _cameraTransform = cameraTransform;

            _view.Construct();
            interaction.OnCurrentChanged += OnCurrentChanged;
            update.Register(this);
            _dispose = Disposable.Create(() =>
            {
                interaction.OnCurrentChanged -= OnCurrentChanged;
                update.Unregister(this);
                _view.Dispose();
            });
        }

        public void OnUpdate(float deltaTime)
        {
            if (_view.IsShown)
                _view.FaceCamera(_cameraTransform.rotation);
        }

        void OnCurrentChanged(IInteractable target)
        {
            if (target != null)
                _view.ShowAt(target.Position, _cameraTransform.rotation);
            else
                _view.Hide();
        }

        public void Dispose() => _dispose.Dispose();
    }
}
