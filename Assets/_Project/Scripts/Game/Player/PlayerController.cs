using System;
using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hollowmere
{
    // adds the CharacterController auomatically and unity won't let you remove it
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private float lookSensitivity = 0.08f;
        [SerializeField] private float gravity = -20f;

        private CharacterController characterController;
        // camera tilt (up/down)
        private float cameraPitch;

        // fall speed
        private float verticalVelocity;

        void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (playerCamera == null)
            {
                playerCamera = GetComponent<Camera>();
            }
        }

        void Start()
        {
            LockCursor();
        }

        void Update()
        {
            HandleCursor();

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                HandleLook();
            }

            HandleMovement();
            HandleJump();
        }

        void HandleCursor()
        {
            if (Keyboard.current == null || Mouse.current == null)
            {
                return;
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                UnlockCursor();
            }

            if (Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            {
                LockCursor();
            }
        }

        void HandleLook()
        {
            if (Mouse.current == null || playerCamera == null)
            {
                return;
            }

            UnityEngine.Vector2 mouseDelta =  Mouse.current.delta.ReadValue() * lookSensitivity;

            transform.Rotate(0f, mouseDelta.x, 0f);

            cameraPitch = Mathf.Clamp(
                cameraPitch - mouseDelta.y,
                -70f,
                70f
            );

            playerCamera.transform.localRotation = UnityEngine.Quaternion.Euler(cameraPitch, 0f, 0f);
        }

        private void HandleMovement()
        {
            UnityEngine.Vector3 input = UnityEngine.Vector3.zero;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed) input.z += 1f;
                if (Keyboard.current.sKey.isPressed) input.z -= 1f;
                if (Keyboard.current.dKey.isPressed) input.x += 1f;
                if (Keyboard.current.aKey.isPressed) input.x -= 1f;
            }

            input = UnityEngine.Vector3.ClampMagnitude(input, 1f);

            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * Time.deltaTime;

            UnityEngine.Vector3 movement = transform.TransformDirection(input) * moveSpeed;
            movement.y = verticalVelocity;

            characterController.Move(movement * Time.deltaTime);
        }

        private void HandleJump()
        {
            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (Keyboard.current != null)
            {
                if (Keyboard.current.spaceKey.wasPressedThisFrame && characterController.isGrounded)
                {
                    verticalVelocity = (float)Math.Sqrt(jumpHeight * -2f * gravity);
                    
                } 
            }
        }

        private void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

    }
}