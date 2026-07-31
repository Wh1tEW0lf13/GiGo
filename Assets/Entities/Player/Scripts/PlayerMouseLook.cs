using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMouseLook : MonoBehaviour
{
    InputAction _inputForMouse;
    [SerializeField] private float sensitivity = 100f;
    private float xRotation = 0f;
    private Transform body;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _inputForMouse = InputSystem.actions.FindAction("Look");
        body = transform.parent.GetComponentInParent<Transform>();
    }
    // Update is called once per frame
    void Update()
    {
        Vector2 lookInput = _inputForMouse.ReadValue<Vector2>();

        float mouseX = lookInput.x * sensitivity * Time.deltaTime;
        float mouseY = lookInput.y * sensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Math.Clamp(xRotation, -90f, 90f);
        
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        body.Rotate(Vector3.up * mouseX);

    }
    
}
