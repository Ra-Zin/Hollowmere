using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Hollowmere
{
    public class JournalUI : MonoBehaviour
    {
        // the actual window/panle in the UI. We will turn this on and off
        [SerializeField] private GameObject journalPanel;

        // text box inside the panel where the clues will be written
        [SerializeField] private Text journalText;

        // the link to the player, so we can read their memory bank
        [SerializeField] private PlayerInteraction playerInteraction;

        private void Start()
        {
            // Safety check: Did i forget to drag and drop references in the Unity
            if (journalPanel == null || journalText == null || playerInteraction == null)
            {
                Debug.LogError("Some references are/is missing", this);

                // turn off the script so it doesn't crash the game
                // prevents Update() from running
                enabled = false; 
                return;
            }

            // fill the text with data once at the start of the game
            RefreshJournal();

            // hide the journal panel when the game starts
            journalPanel.SetActive(false);
        }

        private void Update()
        {
            // is the keyboard connected ?
            if (Keyboard.current == null) return;

            // did the player press 'J' btn just now ?
            if (Keyboard.current.jKey.wasPressedThisFrame)
            {
                // flip the state of the panel
                journalPanel.SetActive(!journalPanel.activeSelf);
            }

            // if the journal is currently open, update the text
            if (journalPanel.activeSelf)
            {
                RefreshJournal();
            }
        }

        private void RefreshJournal()
        {
            // get the player's memory bank
            PlayerKnowledge knowledge = playerInteraction.Knowledge;

            // create a string builder
            StringBuilder text = new StringBuilder();

            // add the title and two blank lines
            text.Append("JOURNAL").AppendLine().AppendLine();

            // check if the journal is empty
            if (knowledge.Count == 0)
            {
                text.Append("No clues discovered yet.");
            }
            else
            {
                // loop through every clue in the memory bank
                for (int i = 0; i < knowledge.Count; i++)
                {
                    KnowledgeEntry entry = knowledge.Entries[i];

                    // Build the text for the clue
                    // i + 1 makes it start at 1 instead of 0
                    text.Append(i + 1)
                        .Append(". ")
                        .AppendLine(entry.Text)
                        .AppendLine(); // adds a blank line between the clues

                }
            }

            // convert the string builder to the normal string and put it on the screen
            journalText.text = text.ToString();

        }
    }
}