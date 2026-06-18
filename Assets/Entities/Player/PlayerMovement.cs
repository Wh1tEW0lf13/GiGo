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
        private Vector3 _movement;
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
            _movement = (transform.right * _playerMove.x) + (transform.forward * _playerMove.y);
            

            if (_inputForJump.WasPressedThisFrame() && _isGrounded)
            {
                Jumping(_rb, playerJumpHeight);
            }
        }

        private void FixedUpdate()
        {
            Walking(_movement, _rb, playerWalkingSpeed);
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
