using System.Collections.Generic;
using Entities.Player.Scripts;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI.Scripts
{
    public class InventoryBarScript : MonoBehaviour
    {
        private UIDocument _uiDocument;
        private List<VisualElement> _inventorySlots;
        [SerializeField] private Texture2D defaultImage;
        [SerializeField] private Texture2D highlightImage;

        private void Awake()
        {
            _inventorySlots = new List<VisualElement>();
            _uiDocument = GetComponent<UIDocument>();
            var inventoryBar = _uiDocument.rootVisualElement.Q<VisualElement>("InventoryBar");

            if (inventoryBar != null)
            {
                foreach (var child in inventoryBar.Children())
                {
                    _inventorySlots.Add(child);
                }
            }
            else
            {
                Debug.LogWarning("Inventory Bar Not Found");
            }
        }

        private void OnEnable()
        {
            PlayerStoreAction.OnSlotIconChanged += SetNewSlotIcon;
            PlayerStoreAction.OnSlotIconCleared += DeleteSlotIcon;
            PlayerStoreAction.OnSlotHighlightChanged += SetDefaultSlotIcon;
        }

        private void OnDisable()
        {
            PlayerStoreAction.OnSlotIconChanged -= SetNewSlotIcon;
            PlayerStoreAction.OnSlotIconCleared -= DeleteSlotIcon;
            PlayerStoreAction.OnSlotHighlightChanged -= SetDefaultSlotIcon;
        }

        private void SetNewSlotIcon(int slot, Texture2D icon)
        {
            _inventorySlots[slot].Q<Image>("item").image = icon;
        }

        private void DeleteSlotIcon(int slot)
        {
            _inventorySlots[slot].Q<Image>("item").image = null;
        }

        private void SetDefaultSlotIcon(int slot, bool isHighlighted)
        {
            _inventorySlots[slot].style.backgroundImage = isHighlighted
                ? new StyleBackground(highlightImage)
                : new StyleBackground(defaultImage);
        }
    }
}