using System;
using UI.Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Entities.Player.Scripts
{
    public class PlayerMovement : Movement
    {
        //Input
        private InputAction _inputForMove;
        private InputAction _inputForJump;
        private InputAction _inputForSprint;
        private InputAction _inputForFlashlight;
        private InputAction _closeApplication;
        
        private Rigidbody _rb;
        private bool _isSprinting;
        
        [Header("Stamina")]
        public float currentStamina;
        [SerializeField] private float staminaRecoveryDelay;
        [SerializeField] private int staminaRecoveryTime;
        [SerializeField] private float maxStamina;
        [SerializeField] private float staminaRecoveryMultiple;
        [SerializeField] private float playerSprintStaminaCost;
        
        [Header("Walking")]
        [SerializeField] private float playerWalkingSpeed;
        [SerializeField] private float playerJumpHeight;
        [SerializeField] private float playerSprintSpeed;
        private Vector2 _playerMove;
        private Vector3 _movement;

        [Header("Other")]
        [SerializeField] private bool isGrounded;
        [SerializeField] private Transform cameraTransform;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _inputForMove = InputSystem.actions.FindAction("Move");
            _inputForJump = InputSystem.actions.FindAction("Jump");
            _inputForSprint = InputSystem.actions.FindAction("Sprint");
            _inputForFlashlight = InputSystem.actions.FindAction("Flashlight");
            _closeApplication = InputSystem.actions.FindAction("CloseApplication");
            currentStamina = maxStamina;
        }

        private void Update()
        {
            _playerMove = _inputForMove.ReadValue<Vector2>();
            
            Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 camRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;

            _movement = (camRight * _playerMove.x) + (camForward * _playerMove.y);
            
            var wantsToSprint = _inputForSprint.IsInProgress() && _playerMove.sqrMagnitude > 0.01f;

            if (wantsToSprint && currentStamina > 0f)
            {
                _isSprinting = true;
                UseStamina(playerSprintStaminaCost);
                staminaRecoveryDelay = staminaRecoveryTime;
            }
            else
            {
                _isSprinting = false;

                if (staminaRecoveryDelay <= 0f)
                {
                    StaminaRecovery(staminaRecoveryMultiple);
                }
                else
                {
                    staminaRecoveryDelay -= Time.deltaTime;
                }
            }
        }
        
        private void FixedUpdate()
        {
            var currentSpeed = _isSprinting ? playerSprintSpeed : playerWalkingSpeed;
            Walking(_movement, _rb, currentSpeed);
        }

        private void OnEnable()
        {
            _inputForJump.performed += OnJump;
            _closeApplication.performed += CloseApplication;
        }

        private void OnDisable()
        {
            _inputForJump.performed -= OnJump;
            _closeApplication.performed -= CloseApplication;
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (isGrounded)
            {
                isGrounded = false;
                Jumping(_rb, playerJumpHeight);
            }
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            if (!isGrounded && collision.gameObject.CompareTag("Ground"))
                isGrounded = true;
        }

        private void StaminaRecovery(float multiplier)
        {
            if (staminaRecoveryDelay <= 0)
            {
                currentStamina += 1f * multiplier * Time.deltaTime;
                currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
                
                VitalityBarScript.Instance.ChangeSprint((currentStamina/maxStamina)*100);
            }
        }

        private void UseStamina(float multiplier)
        {
            currentStamina -= multiplier * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
            
            VitalityBarScript.Instance.ChangeSprint((currentStamina/maxStamina)*100);
        }

        private static void CloseApplication(InputAction.CallbackContext context)
        {
            Application.Quit();
        }
    }
}
