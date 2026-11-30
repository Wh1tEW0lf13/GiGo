using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Entities.Player.Scripts
{
    public class PlayerMouseLook : MonoBehaviour
    {
        private InputAction _inputForMouse;
        [SerializeField] private float sensitivity = 0.1f;
        private float _xRotation;
        private float _yRotation;
        private Transform _body;
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            _inputForMouse = InputSystem.actions.FindAction("Look");
            
            if (_body == null)
            {
                Rigidbody rb = GetComponentInParent<Rigidbody>();
                _body = rb != null ? rb.transform : transform.parent;
            }
            
            if (_body != null)
            {
                _yRotation = _body.eulerAngles.y;
            }
        }
        // Update is called once per frame
        private void Update()
        {
            var lookInput = _inputForMouse.ReadValue<Vector2>();

            var mouseX = lookInput.x * sensitivity;
            var mouseY = lookInput.y * sensitivity;

            _xRotation -= mouseY;
            _xRotation = Math.Clamp(_xRotation, -90f, 90f);
            
            _yRotation += mouseX;
        
            transform.localRotation = Quaternion.Euler(_xRotation, _yRotation, 0f);
        }
    }
}
