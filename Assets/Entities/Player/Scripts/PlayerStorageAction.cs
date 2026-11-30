using System;
using Items.Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Entities.Player.Scripts
{
    public class PlayerStoreAction : MonoBehaviour
    {
        public static event Action<int, Texture2D> OnSlotIconChanged;
        public static event Action<int> OnSlotIconCleared;
        public static event Action<int, bool> OnSlotHighlightChanged;

        private LayerMask _mask;
        private InventoryItem[] _barInventory;
        private InputAction _inputForInteract;
        private InputAction _inputForDrop;
        private InputAction _inputForAttack;
        private InputAction _inputForConsumption;
        private InputAction _inputForSwitchInventoryCellScroll;
        private InputAction _inputForSwitchInventoryCellNumbers;
        private int _chosenItemIndex;
        private InventoryItem _chosenItem;

        [SerializeField] private PlayerVitality playerVitality;
        [SerializeField] private GameObject dropPosition;
        [SerializeField] private float rayDistance = 3f;
        [SerializeField] private LayerMask hitLayer = ~0;

        private void Awake()
        {
            _mask = LayerMask.GetMask("Pickable");
            _inputForInteract = InputSystem.actions.FindAction("Interact");
            _inputForDrop = InputSystem.actions.FindAction("DropItem");
            _inputForSwitchInventoryCellNumbers = InputSystem.actions.FindAction("SwitchInventoryCell");
            _inputForAttack = InputSystem.actions.FindAction("Attack");
            _inputForConsumption = InputSystem.actions.FindAction("Consumption");
            _inputForSwitchInventoryCellScroll = InputSystem.actions.FindAction("ScrollAction");
            _barInventory = new InventoryItem[10];
        }

        private void OnEnable()
        {
            _inputForSwitchInventoryCellNumbers.performed += OnSlotSwitchNumbers;
            _inputForSwitchInventoryCellScroll.performed += OnSlotSwitchScroll;
            _inputForInteract.started += Interact;
            _inputForDrop.performed += DropAction;
            _inputForAttack.started += Attack;
            _inputForConsumption.performed += Consumption;
        }

        private void OnDisable()
        {
            _inputForSwitchInventoryCellNumbers.performed -= OnSlotSwitchNumbers;
            _inputForSwitchInventoryCellScroll.performed -= OnSlotSwitchScroll;
            _inputForInteract.started -= Interact;
            _inputForDrop.performed -= DropAction;
            _inputForAttack.started -= Attack;
            _inputForConsumption.performed -= Consumption;
        }

        private void OnSlotSwitchNumbers(InputAction.CallbackContext context)
        {
            if (int.TryParse(context.control.name, out var index))
            {
                index -= 1;
                if (index < 0)
                    index = 9;

                SwitchActiveSlot(index);
            }
        }

        private void OnSlotSwitchScroll(InputAction.CallbackContext context)
        {
            var scrollValue = _inputForSwitchInventoryCellScroll.ReadValue<float>();

            switch (scrollValue)
            {
                case > 0f:
                {
                    var nextIndex = (_chosenItemIndex + 1) % _barInventory.Length;
                    SwitchActiveSlot(nextIndex);
                    break;
                }
                case < 0f:
                {
                    var prevIndex = _chosenItemIndex - 1 < 0 ? _barInventory.Length - 1 : _chosenItemIndex - 1;
                    SwitchActiveSlot(prevIndex);
                    break;
                }
            }
        }

        private void SwitchActiveSlot(int newIndex)
        {
            OnSlotHighlightChanged?.Invoke(_chosenItemIndex, false);
            _chosenItemIndex = newIndex;
            _chosenItem = _barInventory[_chosenItemIndex];
            OnSlotHighlightChanged?.Invoke(_chosenItemIndex, true);
        }

        private void Interact(InputAction.CallbackContext context)
        {
            var fwd = transform.TransformDirection(Vector3.forward);

            if (Physics.Raycast(transform.position, fwd, out var hit, 3f))
            {
                var valuablesScript = hit.transform.GetComponent<ValuablesScript>();

                if (!valuablesScript) return;

                var isPicked = false;

                if (_barInventory[_chosenItemIndex] == null)
                {
                    _barInventory[_chosenItemIndex] = valuablesScript.InventoryItem;
                    _chosenItem = valuablesScript.InventoryItem;
                    isPicked = true;
                }
                else
                {
                    for (var i = 0; i < _barInventory.Length; i++)
                    {
                        if (_barInventory[i] == null)
                        {
                            _barInventory[i] = valuablesScript.InventoryItem;
                            SwitchActiveSlot(i);
                            isPicked = true;
                            break;
                        }
                    }
                }

                if (isPicked)
                {
                    OnSlotIconChanged?.Invoke(_chosenItemIndex, valuablesScript.InventoryItem.ValuablesData.icon);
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

            if (Physics.Raycast(transform.position, fwd, out var hit, 5f, _mask))
            {
                
            }
        }

        private void DropAction(InputAction.CallbackContext context)
        {
            if (_chosenItem != null)
            {
                var newItem = _barInventory[_chosenItemIndex];
                var itemObject = Instantiate(newItem.ValuablesData.itemObject, dropPosition.transform.position, transform.rotation);
                itemObject.GetComponent<ValuablesScript>().InsertStats(newItem);
                DeleteItemFromEq();
            }
        }

        private void Consumption(InputAction.CallbackContext context)
        {
            if (_chosenItem is { IsFood: true })
            {
                playerVitality.ConsumeFood(_chosenItem.FoodData.food, _chosenItem.FoodData.water);
                DeleteItemFromEq();
            }
        }

        private void DeleteItemFromEq()
        {
            _chosenItem = null;
            _barInventory[_chosenItemIndex] = null;
            OnSlotIconCleared?.Invoke(_chosenItemIndex);
        }

        private void OnDrawGizmos()
        {
            Vector3 origin = transform.position;
            Vector3 direction = transform.forward;

            if (Physics.Raycast(origin, direction, out RaycastHit hit, rayDistance, hitLayer))
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(origin, hit.point);
                Gizmos.DrawWireSphere(hit.point, 0.1f);
            }
            else
            {
                Gizmos.color = Color.red;
                Gizmos.DrawRay(origin, direction * rayDistance);
            }
        }
    }
}