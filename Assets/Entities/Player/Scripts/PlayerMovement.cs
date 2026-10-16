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
        
        private Rigidbody _rb;
        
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
        [SerializeField] private PlayerFlashlight flashlight;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _inputForMove = InputSystem.actions.FindAction("Move");
            _inputForJump = InputSystem.actions.FindAction("Jump");
            _inputForSprint = InputSystem.actions.FindAction("Sprint");
            _inputForFlashlight = InputSystem.actions.FindAction("Flashlight");

            currentStamina = maxStamina;
        }

        private void Update()
        {
            if (staminaRecoveryDelay <= 0)
            {
                StaminaRecovery(staminaRecoveryMultiple);
            }
            else
            {
                staminaRecoveryDelay -= Time.deltaTime;
            }
        }
        
        private void FixedUpdate()
        {
            _playerMove = _inputForMove.ReadValue<Vector2>();
            _movement = (transform.right * _playerMove.x) + (transform.forward * _playerMove.y);
            if (_inputForSprint.IsInProgress() && currentStamina > 0)
            {
                Walking(_movement, _rb, playerSprintSpeed);
                UseStamina(playerSprintStaminaCost);
                staminaRecoveryDelay = staminaRecoveryTime;
            }
            else
                Walking(_movement, _rb, playerWalkingSpeed);
        }

        private void OnEnable()
        {
            _inputForJump.performed += OnJump;
            _inputForFlashlight.performed += OnFlashlight;
        }

        private void OnDisable()
        {
            _inputForJump.performed -= OnJump;
            _inputForFlashlight.performed -= OnFlashlight;
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (isGrounded)
            {
                isGrounded = false;
                Jumping(_rb, playerJumpHeight);
            }
        }

        private void OnFlashlight(InputAction.CallbackContext context)
        {
            flashlight.EnableOrDisableLight();
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Ground"))
                isGrounded = true;
        }

        private void StaminaRecovery(float multiplier)
        {
            if (currentStamina <= maxStamina && staminaRecoveryDelay <= 0)
            {
                currentStamina += 1f * multiplier * Time.deltaTime;
                VitalityBarScript.Instance.ChangeSprint((currentStamina/maxStamina)*100);
            }
        }

        private void UseStamina(float multiplier)
        {
            if(currentStamina > 0)
                currentStamina -= multiplier * Time.deltaTime;
            if (currentStamina < 0)
            {
                currentStamina = 0f;
            }
            VitalityBarScript.Instance.ChangeSprint((currentStamina/maxStamina)*100);
        }
    }
}
