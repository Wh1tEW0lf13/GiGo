using UnityEngine;

namespace Items.Scripts
{
    public class ValuablesScript : MonoBehaviour
    {
        [SerializeField] private ValuablesData valuablesData;
        [SerializeField] private FoodData foodData;
        public InventoryItem InventoryItem;

        private void Start()
        {
            valuablesData.itemName = gameObject.name;
            InventoryItem = foodData != null ? new InventoryItem(valuablesData, foodData) : new InventoryItem(valuablesData);
        }

        public void InsertStats(InventoryItem inventoryItem)
        {
            InventoryItem = inventoryItem;
        }
    }
}
