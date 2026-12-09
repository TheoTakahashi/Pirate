using UnityEngine;

namespace Game.Runtime.Interaction
{
    public interface IInteractable
    {
        Vector3 Position { get; }
        float PromptRadius { get; }
        bool CanInteract { get; }
        void Interact();
    }
}
