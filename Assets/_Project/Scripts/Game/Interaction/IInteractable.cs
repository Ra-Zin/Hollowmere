using UnityEngine;

namespace Hollowmere
{
    public interface IInteractable
    {
        string InteractionPrompt {get;}
        
        void Interact(PlayerInteraction interactor);
    }
}
