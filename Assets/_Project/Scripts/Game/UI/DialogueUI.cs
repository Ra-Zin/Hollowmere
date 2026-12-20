using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Hollowmere
{
    public class DialogueUI : MonoBehaviour
    {
        // main window/panel for dialogue
        [SerializeField] private GameObject dialoguePanel;

        // text box for character's name
        [SerializeField] private Text speakerText;

        // text box for the actual dialogue message
        [SerializeField] private Text bodyText;

        // public property that tells the world if the window is open
        // it checks if the panel exists first and checks if the panel is active
        public bool IsOpen => dialoguePanel != null && dialoguePanel.activeSelf;

        // a resuable method to check the references
        private bool HasRequiredReferences()
        {
            // returns true only if all three parts exists
            return dialoguePanel != null || speakerText != null || bodyText != null;
        }

        private void Start()
        {
            if (!HasRequiredReferences())
            {
                Debug.LogError("DialogueUI is missing references", this);

                enabled = false;
                return;
            }

            // hidel dialogueUI panel
            dialoguePanel.SetActive(false);
        }

        private void Update()
        {
            // if any of these are true, stop immediately
            if (!IsOpen || Keyboard.current == null || !Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                return;
            }

            // if all checks were passes, close the window
            Close();
        }

        public void Show(string speakerName, string message)
        {
            // Safety check: Don't try to show text if the parts are missing
            if (!HasRequiredReferences())
            {
                Debug.LogError("Cannot show dialogue. Missing reference.", this);
                return;
            }

            // put the speaker's name in the top text box
            speakerText.text = speakerName;

            // puts the message in the bottom text box
            bodyText.text = message + "\n\n[Space] Close";

            // turn on the panel so the player can see
            dialoguePanel.SetActive(true);
        }

        public void Close()
        {
            // Safety check: Only try to turn it off if it actually exists.
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
        }
    }
}