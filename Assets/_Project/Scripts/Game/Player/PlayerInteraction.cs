using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hollowmere
{
    public class PlayerInteraction : MonoBehaviour
    {
        // player's eyes 
        [SerializeField] private Camera playerCamera;

        // how close/far player must be to interact with things ?
        [SerializeField] private float reach = 50f;

        // how high should the prompt flow from the interactable object ?
        [SerializeField] private float worldPadding = 0.25f;
        [SerializeField] private float screenPadding = 8f;

        public PlayerKnowledge Knowledge { get; } = new PlayerKnowledge();

        private IInteractable currentInteractable;
        private GameObject currentInteractableObject;

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>();
            }
        }

        private void Update()
        {
            // Update what we are looking at every frame
            UpdateCurrentInteractable();

            // check if keyboard exists
            if (Keyboard.current == null) return;

            // Check if 'E' was just pressed
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                // try interacting with that thing
                TryInteract();
            }
        }

        private void TryInteract()
        {
            // if we aren't looking at anything, do nothing
            if (currentInteractable == null)
            {
                Debug.Log("Nothing to interact with");
                return;
            }

            // if we are looking at something, tell the object to interact
            currentInteractable.Interact(this);
        }

        private void UpdateCurrentInteractable()
        {
            // Resets what we are looking at every frame
            currentInteractable = null;
            currentInteractableObject = null;

            UnityEngine.Vector3 origin = playerCamera.transform.position;
            UnityEngine.Vector3 direction = playerCamera.transform.forward;

            // Creates the invisible laser/raycast
            Ray ray = new Ray(
                origin, // Starts the laser from the camera
                direction   // Points the laser to where camera is looking
            );

            // Check if the laser is hitting something
            Debug.DrawLine(origin, origin + direction * reach, Color.yellow);

            // Gather every collider the ray crosses up to 'reach'
            RaycastHit[] hits = Physics.RaycastAll(ray, reach);

            // Check the nearest object first as RaycaltAll doesnot guranatee the hit order
            System.Array.Sort(
                hits,
                (a, b) => a.distance.CompareTo(b.distance)
            );

            // Shoots the laser and see if it hits anything
            foreach (RaycastHit hit in hits)
            {
                // Skips the player tagged colliders
                if (HasPlayerTag(hit.collider.gameObject))
                {
                    continue;
                }

                // if it hits something, check if that thing is interactable
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable is Component interactableComponent)
                {
                    currentInteractable = interactable;
                    currentInteractableObject = interactableComponent.gameObject;
                }

                break;
            }
        }

        private bool HasPlayerTag(GameObject targetObject)
        {
            return targetObject.CompareTag("Player") || targetObject.transform.root.CompareTag("Player");
        }

        private void OnGUI()
        {
            // only show text if we are looking at something
            if (currentInteractable == null || currentInteractableObject == null) return;

            // Gets the combined bounding box of all the target objects and its child meshes
            Bounds bounds = GetTargetBounds(currentInteractableObject);

            // Pick a 3d point centered over X/Z and slightly above the top edge
            UnityEngine.Vector3 worldTop = new UnityEngine.Vector3(bounds.center.x, bounds.max.y + worldPadding, bounds.center.z);


            // Convert 3d point to 2d screen space/pixels
            UnityEngine.Vector3 screenPos = playerCamera.WorldToScreenPoint(worldTop);

            // if z <= 0, the point is behind the screen/camera
            if (screenPos.z <= 0f) return;

            // Set up text style
            GUIStyle promptStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter, //Centre the text
                fontSize = 60
            };

            // Create text string
            string promptText = $"[E] {currentInteractable.InteractionPrompt}";

            float width = 500f;
            float height = 200f;

            float guiY = Screen.height - screenPos.y;

            // Calculate where to put the text on screen
            Rect labelRect = new Rect(
                screenPos.x - (width * 0.5f), // X Position (Centres the text)
                guiY - height - screenPadding,         // Y Position (50% down the screen)
                width,                         // Width
                height                           // Height
            );

            // Draws the text
            GUI.Label(labelRect, promptText, promptStyle);
        }

        private Bounds GetTargetBounds(GameObject obj)
        {
            // Collect all the renderers on the gameObject and its children
            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();

            // if the obj has no visible mesh/sprite, fall back to zero-size box at its pivot
            if (renderers.Length == 0)
            {
                return new Bounds(obj.transform.position, UnityEngine.Vector3.zero);
            }

            // Starts with the first renderes's world-space bounding box
            Bounds combined = renderers[0].bounds;

            // grow the box to include every remaining child renderer
            for (int i = 1; i < renderers.Length; i++)
            {
                combined.Encapsulate(renderers[i].bounds);
            }

            return combined;
        }
    }
}