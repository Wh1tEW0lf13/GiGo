using System;
using System.Collections.Generic;
using Items.Scripts;
using UI.Scripts;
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
        [SerializeField] private ValuablesData[] barInventory;
        private InputAction _inputForInteract;
        private InputAction _inputForDrop;
        private InputAction _inputForNext;
        private InputAction _inputForPrev;
        private InputAction _hitAction;
        private InputAction _inputForChosenInventoryCell;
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
            _inputForChosenInventoryCell = InputSystem.actions.FindAction("ScrollAction");
            barInventory = new ValuablesData[10];
        }
    
        void Update()
        {
            Vector3 fwd = transform.TransformDirection(Vector3.forward);
        
            if (Physics.Raycast(transform.position, fwd, out var hit, 50f, _mask))
            {
                if (_inputForInteract.WasPressedThisFrame())
                {
                    var isPicked = false;
                    var valuablesScript = hit.transform.GetComponent<ValuablesScript>();
                    valuablesScript.valuablesData.ItemHp = valuablesScript.hp;

                    if (!barInventory[chosenItemIndex])
                    {
                        barInventory[chosenItemIndex] = valuablesScript.valuablesData;
                        _chosenItem  = valuablesScript.valuablesData;
                        isPicked = true;
                    }
                    else
                    {
                        for (var i = 0; i < barInventory.Length; i++)
                        {
                            if (!barInventory[i])
                            {
                                barInventory[i] = valuablesScript.valuablesData;
                                chosenItemIndex = i;
                                isPicked = true;
                                break;
                            }
                        }
                    }

                    if (isPicked)
                    {
                        InventoryBarScript.Instance.SetNewSlotIcon(chosenItemIndex, valuablesScript.valuablesData.Icon);                 
                        Destroy(hit.transform.gameObject);
                    }
                    else
                    {
                        Debug.Log("All cells are occupied");
                    }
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
            
            if (_inputForDrop.WasPressedThisFrame())
            {
                if (_chosenItem)
                {
                    DropAction(barInventory[chosenItemIndex]);
                    barInventory[chosenItemIndex] =  null;
                    InventoryBarScript.Instance.DeleteSlotIcon(chosenItemIndex);
                    _chosenItem = null;
                }
            }
            
            var scrollValue = _inputForChosenInventoryCell.ReadValue<float>();
 
            if (scrollValue > 0f)
            {
                InventoryBarScript.Instance.SetDefaultSlotIcon(chosenItemIndex, false);
                chosenItemIndex++;
                if (chosenItemIndex >= barInventory.Length)
                    chosenItemIndex = 0;
                _chosenItem = barInventory[chosenItemIndex];
                InventoryBarScript.Instance.SetDefaultSlotIcon(chosenItemIndex, true);
            }
            else if (scrollValue < 0f)
            {
                InventoryBarScript.Instance.SetDefaultSlotIcon(chosenItemIndex, false);
                chosenItemIndex--;
                if (chosenItemIndex < 0)
                    chosenItemIndex = barInventory.Length - 1;
                _chosenItem = barInventory[chosenItemIndex];
                InventoryBarScript.Instance.SetDefaultSlotIcon(chosenItemIndex, true);
            }
        }
        
        private void DropAction(ValuablesData item)
        {
            var itemObject = Instantiate(item.ItemObject, transform.position, transform.rotation);
            itemObject.GetComponent<ValuablesScript>().hp = item.ItemHp;
        }
    }
}
