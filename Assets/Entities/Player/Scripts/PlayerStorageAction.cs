using System;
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
        private InputAction _inputForDrop;
        private InputAction _inputForNext;
        private InputAction _inputForPrev;
        [SerializeField] private int _chosenItem = 0;

        private void Awake()
        {
            _mask = LayerMask.GetMask("Pickable");
            _inputForInteract = InputSystem.actions.FindAction("Interact");
            _inputForDrop = InputSystem.actions.FindAction("DropItem");
            _inputForNext = InputSystem.actions.FindAction("Next");
            _inputForPrev = InputSystem.actions.FindAction("Previous");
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

            if (_inputForDrop.WasPressedThisFrame() && backpack.Count > 0)
            {
                DropAction(backpack[_chosenItem]);
                backpack.RemoveAt(_chosenItem);
            }

            if (_inputForNext.WasPressedThisFrame() && backpack.Count > 0)
            {
                _chosenItem++;
                _chosenItem = Math.Clamp(_chosenItem, 0, backpack.Count - 1);
            }
            if (_inputForPrev.WasPressedThisFrame() && backpack.Count > 0)
            {
                _chosenItem--;
                _chosenItem = Math.Clamp(_chosenItem, 0, backpack.Count - 1);
            }
        }
        private void DropAction(ValuablesData item)
        {
            _chosenItem--;
            Instantiate(item.ItemObject, transform.position, transform.rotation);
        }
    }
    
}
