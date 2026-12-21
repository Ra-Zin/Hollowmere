using System;
using System.Data.Common;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Hollowmere
{
    public class FixedMysteryManager : MonoBehaviour
    {
        // secret answer to the mystery
        private const string CorrectSpsupectId = "suspect.healer";

        // 'readonly' -> means we cannot replace this array with new one later
        private readonly string[] suspectIds =
        {
          "suspect.elder", "suspect.priest", "suspect.healer", "suspect.fisherman"  
        };

        // these are the names shown to the player
        // this is called 'Parallel Arrays'
        private readonly string[] suspectNames =
        {
            "Village Elder", "Priest", "Healer", "Fisherman"
        };

        [SerializeField] private GameObject accusationPanel;
        [SerializeField] private Text accusationText;

        // is the accusation meny currently visible?
        private bool isAccusationOpen;

        // has the player already made the choice ?
        // if true, the game is over and wait for a restart
        private bool isResolved;

        [Header("Evidence Requirement")]
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private int minimumEvidenceCount = 3;


        private void Start()
        {
            // Safety check: are the UI parts connected ?
            if (accusationPanel == null || accusationText == null)
            {
                Debug.LogError("FixedMysteryManager needs UI reference.", this);

                enabled = false;
                return;
            }

            // set initial states
            isAccusationOpen = false;
            isResolved = false;

            // hide the menu so the player can walk around
            accusationPanel.SetActive(false);
        }

        private void Update()
        {
            // Safety check: is the keyboard there ?
            if (Keyboard.current == null) return;

            // is the game already finished ?
            if (isResolved)
            {
                // if yes, only listen for 'R' to restart
                if (Keyboard.current.rKey.wasPressedThisFrame)
                {
                    RestartScene();
                }

                // stop here and ignore all the keys
                return;
            }

            // did the player press 'B' to open/close the menu ?
            if (Keyboard.current.bKey.wasPressedThisFrame)
            {
                ToggleAccusationPanel();
                return;
            }

            // is the menu actually open ?
            if (!isAccusationOpen) return;

            IsAccused();
        }

        private bool IsAccused()
        {
            int selectedIndex = -1;

            // which suspect did they choose ??
            // 'digit1Key' means 1 key at the top of the keyboard
            if (Keyboard.current.digit1Key.wasPressedThisFrame) 
            {

                selectedIndex = 0;
            }

            else if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                selectedIndex = 1;
            }
                
            else if (Keyboard.current.digit3Key.wasPressedThisFrame) 
            {
                selectedIndex = 2;
            }
            else if (Keyboard.current.digit4Key.wasPressedThisFrame)
            {
                selectedIndex = 3;
            }

            // no suspect was selected
            if (selectedIndex == -1)
            {
                return false;
            }

            // the player attempts an accusation
            // do they have enough evidence ?
            if (!HasMinimumEvidence())
            {
                ShowIncompleteEvidenceMessage();
                return true;
            }

            Accuse(selectedIndex);

            return true;
        }

        private void ToggleAccusationPanel()
        {
           // flip the state
           isAccusationOpen = !isAccusationOpen;
           accusationPanel.SetActive(isAccusationOpen);

           // only build the text if the menu is open
           if (isAccusationOpen)
            {
                RefreshAccusationText();
            } 
        }

        private bool HasMinimumEvidence()
        {
            return playerInteraction != null && playerInteraction.Knowledge.Count >= minimumEvidenceCount;
        }

        private void ShowIncompleteEvidenceMessage()
        {
            StringBuilder text = new StringBuilder();
            
            int foundEvidence = playerInteraction != null ? playerInteraction.Knowledge.Count : 0;

                int remainingEvidence = Mathf.Max(0, minimumEvidenceCount - foundEvidence);

                text.Append("INVESTIGATION INCOMPLETE")
                    .AppendLine()
                    .AppendLine();

                text.Append("EVIDENCE DISCOVERED")
                    .Append("\n" + foundEvidence)
                    .Append('/')
                    .Append(minimumEvidenceCount);
                
                text.AppendLine("You cannot accuse someone without finding the minimum evidence." +
                    "Find remaining evidence before naming a suspect");
                
                text.AppendLine()
                    .AppendLine()
                    .Append("Press B to close");
                
                accusationText.text = text.ToString();
                return;
        }

        private void RefreshAccusationText()
        {
            // use StringBuilder for fast text building
            StringBuilder text = new StringBuilder();

            // Add title and warning.
            text.Append("MAKE AN ACCUSATION").AppendLine().AppendLine();
            text.Append("Early accusation is allowed, but risky.").AppendLine().AppendLine();

            // Loop through the names array to build the list.
            for (int i = 0; i < suspectNames.Length; i++)
            {
                text.Append(i + 1)          // Human numbering (1, 2, 3, 4)
                    .Append(". ")
                    .AppendLine(suspectNames[i]);
            }

            // Add instructions at the bottom.
            text.AppendLine().Append("Press 1-4 to accuse, or B to cancel.");

            // Push the final text to the screen.
            accusationText.text = text.ToString();
        }

        public int Accuse(int suspectIndex)
        {
            // close the menu and lock the game
            // prevents the player from accusing again
            isAccusationOpen = false;
            isResolved = true;

            // get the ID of the chosen suspect using the index
            string selectedSpuspectId = suspectIds[suspectIndex];

            // check if it matches the secret answer
            bool isCorrect = selectedSpuspectId == CorrectSpsupectId;

            // show the result on the screen
            if (isCorrect)
            {
                accusationText.text = "RESOLUTION\n\nYour accusation is correct...\n\nPress R to restart.";
            }
            else
            {
                accusationText.text = "ACCUSATION FAILED\n\nYou accused the " + suspectNames[suspectIndex] + ". The culprit escaped. \n\nPress R to restart";
            }

            // printing in the console
            Debug.Log(isCorrect ? "Correct accusation." : "Wrong accusation.");

            if (isCorrect) return 1;
            else return 0;
        }

        private void RestartScene()
        {
            // gets the name of the current scene and loads it again
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
} 