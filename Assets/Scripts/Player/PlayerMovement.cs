using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : Movement
    {
        private InputAction _inputForMove;
        private InputAction _inputForJump;
        private bool _isGrounded;
        
        private Vector2 _playerMove;
        private Rigidbody _rb;
        
        [SerializeField] private float playerWalkingSpeed;
        [SerializeField] private float playerJumpHeight;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _inputForMove = InputSystem.actions.FindAction("Move");
            _inputForJump = InputSystem.actions.FindAction("Jump");
        }

        private void Update()
        {
            
            _playerMove = _inputForMove.ReadValue<Vector2>();
            Vector3 movement = new Vector3(_playerMove.x, 0, _playerMove.y);

            if (!_isGrounded) return;
            
            Walking(movement, _rb, playerWalkingSpeed);

            if (_inputForJump.WasPressedThisFrame())
            {
                Jumping(_rb, playerJumpHeight);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
             if (collision.gameObject.CompareTag("Ground"))
                 _isGrounded = true;
        }
        

        private void OnCollisionExit(Collision other)
        {
            if(other.gameObject.CompareTag("Ground"))
                _isGrounded = false;
        
        }
    }
}
