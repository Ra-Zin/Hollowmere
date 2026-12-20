using UnityEngine;

namespace Hollowmere
{
    public class ClueInteractable : MonoBehaviour, IInteractable
    {
        // Need a short text for the screen
        [SerializeField] private string prompt = "Inspect clue";

        // Need a unique id for memory bank
        [SerializeField] private string clueId = "clue.test.muddy_footprint";

        // Need the long text for the journal
        // As it will be very long, I will add [TextArea] right now
        [SerializeField] 
        [TextArea] private string journalText = "A muddy footprint..."; 

        // C# will throw errors
        // Iy will say: "You promised to follow the IInteractable rules, but didnt write them"

        // changed the dummy text to actually prompt variable
        public string InteractionPrompt => prompt;
        public void Interact (PlayerInteraction interactor)
        {
            // Check 1: Is the player missing ?
            if (interactor == null) 
            {
                Debug.LogError("No player reference.", this);
                return;
            }

            // Check 2: did the designer forget to type the ID in unity ?
            if (string.IsNullOrWhiteSpace(clueId))
            {
                Debug.LogError("Clue ID is empty", this);
                return;
            }

            // ask the player's memory bank to learn this clue
            bool isNew = interactor.Knowledge.TryDiscover(clueId, journalText);

            if (isNew)
            {
                Debug.Log($"[Knowledge] Discovered '{clueId}': {journalText}");
            }
            else
            {
                Debug.Log($"Already knew '{clueId}'. No duplicate added");
            }
        }
    }
}