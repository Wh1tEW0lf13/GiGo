using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI.Scripts
{
    public class InventoryBarScript : MonoBehaviour
    {
        public static InventoryBarScript Instance { get; private set; }
        private UIDocument _uiDocument;
        private List<VisualElement> _inventorySlots;
        [SerializeField] private Texture2D defaultImage;
        [SerializeField] private Texture2D highlightImage;

        private void Awake()
        {
            Instance = this;
            _inventorySlots  = new List<VisualElement>();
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

        public void SetNewSlotIcon(int slot, Texture2D icon)
        {
            _inventorySlots[slot].Q<Image>("item").image =  icon;
        }

        public void DeleteSlotIcon(int slot)
        {
            _inventorySlots[slot].Q<Image>("item").image =  null;
        }
        
        public void SetDefaultSlotIcon(int slot, bool isHighlighted)
        {
            _inventorySlots[slot].style.backgroundImage  = isHighlighted 
                ? new StyleBackground(highlightImage)
                : new StyleBackground(defaultImage);
        }
    }
}
