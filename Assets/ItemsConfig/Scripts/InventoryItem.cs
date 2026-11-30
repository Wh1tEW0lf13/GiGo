using UnityEngine;

namespace Items.Scripts
{
    public class InventoryItem
    {
        public ValuablesData ValuablesData { get; }
        public int ItemValue { get; }
        public int ItemHp { get; set; }
        public int ItemDamage { get; }
        public float ItemWeight { get; set; }
        
        public FoodData FoodData { get; }
        public bool IsFood; 
        
        public InventoryItem(ValuablesData valuablesData)
        {
            ValuablesData = valuablesData;
            ItemValue = valuablesData.itemValue;
            ItemHp = valuablesData.itemHp;
            ItemWeight = valuablesData.itemWeight;
            ItemDamage = valuablesData.itemDamage;
            IsFood = false;
        }

        public InventoryItem(ValuablesData valuablesData, FoodData foodData) : this(valuablesData)
        {
            FoodData = foodData;
            IsFood = true;
        }
    }
}
