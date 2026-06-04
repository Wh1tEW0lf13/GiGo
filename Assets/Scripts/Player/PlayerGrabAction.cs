using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Valuables;

namespace Player
{
    public class PlayerGrabAction : MonoBehaviour
    {
        private LayerMask _mask;
        [SerializeField] private List<ValuablesData> backpack;
        private InputAction _inputForInteract;

        private void Awake()
        {
            _mask = LayerMask.GetMask("Pickable");
            _inputForInteract = InputSystem.actions.FindAction("Interact");
        }
    
        void Update()
        {
            RaycastHit hit;
            Vector3 fwd = transform.TransformDirection(Vector3.forward);
        
            if (Physics.Raycast(transform.position, fwd, out hit, 50f, _mask))
            {
                if (_inputForInteract.WasPressedThisFrame())
                {
                    ValuablesScript valuablesScript = hit.transform.GetComponent<ValuablesScript>();
                    backpack.Add(valuablesScript.valuablesData);
                    Destroy(hit.transform.gameObject);
                }
            }
            Debug.Log(backpack[0].ItemName);
        }
    }
}
