using JetBrains.Annotations;
using Unity.AppUI.UI;
using UnityEngine;

namespace Hollowmere
{
    public class DialogueInteractable : MonoBehaviour, IInteractable
    {
        // [Header] creates a bold title in unity inspector
        [Header("Interaction")]
        [SerializeField] private string prompt = "Inspect clue";

        [Header("Dialogue Content")]
        [SerializeField] private string speakerName = "Villager";

        [SerializeField] 
        [TextArea] private string defaultLine = "I have nothing more to say.";

        [Header("References")]
        [SerializeField] private DialogueUI dialogueUI;

        [Header("Knowledge-dependent line")]
        // the ID of the clue the player must know
        [SerializeField] private string requiredClueId = "";

        // the special line to say if the player knows the clue
        [SerializeField] 
        [TextArea] private string lineWhenClueIsKnown = "I had no idea you knew that.";

        public string InteractionPrompt => prompt;
        public void Interact(PlayerInteraction interactor)
        {
            // Is any reference missing ?
            if (interactor == null || dialogueUI == null)
            {
                Debug.LogError("A reference is missing", this);
                return;
            }

            // creates a temporary variable and set it to the default line.
            string selectedLine = defaultLine;

            // check 1: is the required clue actually set ? ( not empty)
            // check 2: does the player's memory bank knows this clue ?
            bool HasRequiredClue = !string.IsNullOrWhiteSpace(requiredClueId) && interactor.Knowledge.Knows(requiredClueId);

            // if the player knows the clue, swap the text
            if (HasRequiredClue)
            {
                selectedLine = lineWhenClueIsKnown;
            }

            // tells the UI to show the name and the line
            dialogueUI.Show(speakerName, selectedLine);
        }
    }
}