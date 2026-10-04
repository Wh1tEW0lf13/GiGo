using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Entities.Player.Scripts
{
    public class PlayerMovement : Movement
    {
        private InputAction _inputForMove;
        private InputAction _inputForJump;
        private InputAction _inputForSprint;
        [SerializeField] private bool isGrounded;
        
        private Vector2 _playerMove;
        private Vector3 _movement;
        private Rigidbody _rb;
        private PlayerVitality _playerVitality;
        
        [SerializeField] private float playerWalkingSpeed;
        [SerializeField] private float playerJumpHeight;
        [SerializeField] private float playerSprintSpeed;
        [SerializeField] private float playerSprintStaminaCost;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _inputForMove = InputSystem.actions.FindAction("Move");
            _inputForJump = InputSystem.actions.FindAction("Jump");
            _inputForSprint = InputSystem.actions.FindAction("Sprint");
            _playerVitality = GetComponent<PlayerVitality>();
        }

        private void Update()
        {
            _playerMove = _inputForMove.ReadValue<Vector2>();
            _movement = (transform.right * _playerMove.x) + (transform.forward * _playerMove.y);
        }
        
        private void FixedUpdate()
        {
            if (_inputForSprint.IsInProgress() && _playerVitality.currentStamina > 0 && !_playerVitality.staminaRecoveryDelay)
            {
                Walking(_movement, _rb, playerSprintSpeed);
                    _playerVitality.UseStamina(playerSprintStaminaCost);
            }
            else
                Walking(_movement, _rb, playerWalkingSpeed);
        }

        private void OnEnable()
        {
            _inputForJump.performed += OnJump;
        }

        private void OnDisable()
        {
            _inputForJump.performed -= OnJump;
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (isGrounded)
            {
                Jumping(_rb, playerJumpHeight);
            }
        }
        
        private void OnCollisionEnter(Collision collision)
        {
             if (collision.gameObject.CompareTag("Ground"))
                 isGrounded = true;
        }
        

        private void OnCollisionExit(Collision other)
        {
            if(other.gameObject.CompareTag("Ground"))
                isGrounded = false;
        
        }
    }
}
