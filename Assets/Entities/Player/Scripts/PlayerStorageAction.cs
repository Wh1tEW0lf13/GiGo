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
        private InputAction _inputForAttack;
        private InputAction _inputForSwitchInventoryCellScroll;
        private InputAction _inputForSwitchInventoryCellNumbers;
        [SerializeField] private int chosenItemIndex = 0;
        private ValuablesData _chosenItem = null;

        private void Awake()
        {
            _mask = LayerMask.GetMask("Pickable");
            _inputForInteract = InputSystem.actions.FindAction("Interact");
            _inputForDrop = InputSystem.actions.FindAction("DropItem");
            _inputForSwitchInventoryCellNumbers = InputSystem.actions.FindAction("SwitchInventoryCell");
            _inputForAttack = InputSystem.actions.FindAction("Attack");
            _inputForSwitchInventoryCellScroll = InputSystem.actions.FindAction("ScrollAction");
            barInventory = new ValuablesData[10];
        }

        private void OnEnable()
        {
            _inputForSwitchInventoryCellNumbers.performed += OnSlotSwitchNumbers;
            _inputForSwitchInventoryCellScroll.performed += OnSlotSwitchScroll;
            _inputForInteract.started += Interact;
            _inputForDrop.performed += DropAction;
            _inputForAttack.started += Attack;
        }

        private void OnDisable()
        {
            _inputForSwitchInventoryCellNumbers.performed -= OnSlotSwitchNumbers;
            _inputForSwitchInventoryCellScroll.performed -= OnSlotSwitchScroll;
            _inputForInteract.started -= Interact;
            _inputForDrop.performed -= DropAction;
            _inputForAttack.started -= Attack;
        }

        private void OnSlotSwitchNumbers(InputAction.CallbackContext context)
        {
            if (int.TryParse(context.control.name, out var index))
            {
                index -= 1;
                if (index < 0)
                    index = 9;
                
                var barInstance = InventoryBarScript.Instance;
                barInstance.SetDefaultSlotIcon(chosenItemIndex, false);
                chosenItemIndex = index;
                _chosenItem = barInventory[index];
                barInstance.SetDefaultSlotIcon(index, true);
            }
        }
        
        private void OnSlotSwitchScroll(InputAction.CallbackContext context)
        {
            var scrollValue = _inputForSwitchInventoryCellScroll.ReadValue<float>();
            
            switch (scrollValue)
            {
                case > 0f:
                {
                    InventoryBarScript.Instance.SetDefaultSlotIcon(chosenItemIndex, false);
                    chosenItemIndex++;
                    if (chosenItemIndex >= barInventory.Length)
                        chosenItemIndex = 0;
                    _chosenItem = barInventory[chosenItemIndex];
                    InventoryBarScript.Instance.SetDefaultSlotIcon(chosenItemIndex, true);
                    break;
                }
                case < 0f:
                {
                    InventoryBarScript.Instance.SetDefaultSlotIcon(chosenItemIndex, false);
                    chosenItemIndex--;
                    if (chosenItemIndex < 0)
                        chosenItemIndex = barInventory.Length - 1;
                    _chosenItem = barInventory[chosenItemIndex];
                    InventoryBarScript.Instance.SetDefaultSlotIcon(chosenItemIndex, true);
                    break;
                }
            }
        }

        private void Interact(InputAction.CallbackContext context)
        {
            var fwd = transform.TransformDirection(Vector3.forward);
            
            if (Physics.Raycast(transform.position, fwd, out var hit, 50f, _mask))
            {
                var isPicked = false;
                var valuablesScript = hit.transform.GetComponent<ValuablesScript>();
                valuablesScript.valuablesData.ItemHp = valuablesScript.hp;

                if (!barInventory[chosenItemIndex])
                {
                    barInventory[chosenItemIndex] = valuablesScript.valuablesData;
                    _chosenItem = valuablesScript.valuablesData;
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
        }

        private void Attack(InputAction.CallbackContext context)
        {
            var fwd = transform.TransformDirection(Vector3.forward);
            
            if (Physics.Raycast(transform.position, fwd, out var hit, 50f, _mask))
            {
                if (!_chosenItem)
                {
                    PlayerFightScript.Hit(hit.transform.gameObject, 1);
                    return;
                }
                PlayerFightScript.Hit(hit.transform.gameObject, _chosenItem.DamageMultiply);
            }
        }

        private void DropAction(InputAction.CallbackContext context)
        {
            if (_chosenItem)
            {
                var newItem = barInventory[chosenItemIndex];
                var itemObject = Instantiate(newItem.ItemObject, transform.position, transform.rotation);
                itemObject.GetComponent<ValuablesScript>().hp = newItem.ItemHp;
                barInventory[chosenItemIndex] =  null;
                InventoryBarScript.Instance.DeleteSlotIcon(chosenItemIndex);
                _chosenItem = null;
            }
        }
    }
}
