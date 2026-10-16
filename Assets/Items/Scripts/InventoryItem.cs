using UnityEngine;

namespace Items.Scripts
{
    public class InventoryItem
    {
        public string ItemName { get; }
        public int ItemValue { get; }
        public int ItemHp { get; set; }
        public int ItemDamage { get; }
        public float ItemWeight { get; set; }
        public GameObject ItemObject { get; }
        public Texture2D Icon { get; }
        public int Water { get; set; }
        public int Food { get; set; }
        public bool IsFood { get; set; }
        
        public InventoryItem(ValuablesData valuablesData)
        {
            ItemName = valuablesData.itemName;
            ItemValue = valuablesData.itemValue;
            ItemHp = valuablesData.itemHp;
            ItemWeight = valuablesData.itemWeight;
            ItemObject = valuablesData.itemObject;
            ItemDamage = valuablesData.itemDamage;
            Icon = valuablesData.icon;
            IsFood = false;
        }

        public InventoryItem(ValuablesData valuablesData, FoodData foodData)
        {
            ItemName = valuablesData.itemName;
            ItemValue = valuablesData.itemValue;
            ItemHp = valuablesData.itemHp;
            ItemWeight = valuablesData.itemWeight;
            ItemObject = valuablesData.itemObject;
            ItemDamage = valuablesData.itemDamage;
            Icon = valuablesData.icon;
            Water = foodData.water;
            Food = foodData.food;
            IsFood = true;
        }
    }
}
