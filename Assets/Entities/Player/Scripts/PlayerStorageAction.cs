using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Valuables;
using Valuables.Scripts;

namespace Entities.Player.Scripts
{
    public class PlayerStoreAction : MonoBehaviour
    {
        private LayerMask _mask;
        [SerializeField] private List<ValuablesData> backpack;
        private InputAction _inputForInteract;
        private InputAction _inputForDrop;
        private InputAction _inputForNext;
        private InputAction _inputForPrev;
        private InputAction _hitAction;
        [SerializeField] private int chosenItemIndex = 0;
        private ValuablesData _chosenItem = null;

        private void Awake()
        {
            _mask = LayerMask.GetMask("Pickable");
            _inputForInteract = InputSystem.actions.FindAction("Interact");
            _inputForDrop = InputSystem.actions.FindAction("DropItem");
            _inputForNext = InputSystem.actions.FindAction("Next");
            _inputForPrev = InputSystem.actions.FindAction("Previous");
            _hitAction = InputSystem.actions.FindAction("Attack");            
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
                    valuablesScript.valuablesData.ItemHp = valuablesScript.hp;
                    backpack.Add(valuablesScript.valuablesData);
                    Destroy(hit.transform.gameObject);
                }

                if (_hitAction.WasPressedThisFrame())
                {
                    if (!_chosenItem)
                    {
                        PlayerFightScript.Hit(hit.transform.gameObject, 1);
                        return;
                    }
                    PlayerFightScript.Hit(hit.transform.gameObject, _chosenItem.DamageMultiply);
                }
            }
            
            if (_inputForDrop.WasPressedThisFrame() && backpack.Count > 0)
            {
                DropAction(backpack[chosenItemIndex]);
                backpack.RemoveAt(chosenItemIndex);
            }

            if (_inputForNext.WasPressedThisFrame() && backpack.Count > 0)
            {
                chosenItemIndex++;
                chosenItemIndex = Math.Clamp(chosenItemIndex, 0, backpack.Count - 1);
                _chosenItem = backpack[chosenItemIndex];
            }
            if (_inputForPrev.WasPressedThisFrame() && backpack.Count > 0)
            {
                chosenItemIndex--;
                chosenItemIndex = Math.Clamp(chosenItemIndex, 0, backpack.Count - 1);
            }
        }
        private void DropAction(ValuablesData item)
        {
            chosenItemIndex--;
            GameObject itemObject = Instantiate(item.ItemObject, transform.position, transform.rotation);
            itemObject.GetComponent<ValuablesScript>().hp = item.ItemHp;
            if (chosenItemIndex < 0)
            {
                chosenItemIndex = 0;
                _chosenItem = null;
            }
        }
        
    }
    
}
