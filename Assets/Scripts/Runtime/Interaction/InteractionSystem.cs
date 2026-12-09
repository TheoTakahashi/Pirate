using System;
using System.Collections.Generic;
using Game.Runtime.Core;
using Game.Runtime.Manager;
using R3;
using UnityEngine;

namespace Game.Runtime.Interaction
{
    public class InteractionSystem : MonoBehaviour, IUpdatable
    {
        readonly List<IInteractable> _interactables = new();
        UpdateManager _update;
        IDisposable _interactSub;
        Transform _player;

        public IInteractable Current { get; private set; }
        public event Action<IInteractable> OnCurrentChanged;

        public UpdateOrder UpdateOrder => UpdateOrder.Late;

        public void Construct(UpdateManager update, InputManager input)
        {
            _update = update;
            _interactSub = input.InteractPerformed.Subscribe(_ => TryInteractCurrent());
            _update.Register(this);
        }

        public void SetPlayer(Transform player) => _player = player;

        public void Register(IInteractable interactable)
        {
            if (!_interactables.Contains(interactable))
                _interactables.Add(interactable);
        }

        public void Unregister(IInteractable interactable)
        {
            _interactables.Remove(interactable);
            if (ReferenceEquals(Current, interactable))
                SetCurrent(null);
        }

        public void OnUpdate(float deltaTime)
        {
            if (_interactables.Count == 0 || _player == null)
            {
                SetCurrent(null);
                return;
            }

            var playerPos = _player.position;
            IInteractable nearest = null;
            var nearestSq = float.MaxValue;

            for (var i = 0; i < _interactables.Count; i++)
            {
                var interactable = _interactables[i];
                if (!interactable.CanInteract)
                    continue;

                var radius = interactable.PromptRadius;
                var sq = (interactable.Position - playerPos).sqrMagnitude;
                if (sq > radius * radius || sq >= nearestSq)
                    continue;

                nearestSq = sq;
                nearest = interactable;
            }

            SetCurrent(nearest);
        }

        void SetCurrent(IInteractable next)
        {
            if (ReferenceEquals(Current, next))
                return;
            Current = next;
            OnCurrentChanged?.Invoke(next);
        }

        void TryInteractCurrent()
        {
            if (Current == null || !Current.CanInteract)
                return;
            Current.Interact();
        }

        void OnDestroy()
        {
            _interactSub.Dispose();
            _update.Unregister(this);
        }
    }
}
