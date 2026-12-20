using JetBrains.Annotations;
using UnityEngine;

namespace Hollowmere
{
    // Inherit IInteractable to follow the rules
    public class DebugInteractable : MonoBehaviour, IInteractable
    {
        // Prompt the object
        [SerializeField] private string prompt = "Inspect object";
        [SerializeField] [TextArea] private string message = "You inspected the text object";

        // Fulfilling the Interface Rule 1
        public string InteractionPrompt => prompt;

        // fulfilling the Interface Rule 2
        public void Interact(PlayerInteraction interactor)
        {
            Debug.Log($"[Interaction] {message}");
        }
    }
}
