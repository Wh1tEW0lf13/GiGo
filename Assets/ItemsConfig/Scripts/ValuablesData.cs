using UnityEngine;
using UnityEngine.Serialization;

namespace Items.Scripts
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Valuables")]
    public class ValuablesData : ScriptableObject
    {
        public string itemName;
        public int itemValue;
        public int itemHp;
        public float itemWeight;
        public GameObject itemObject;
        public int itemDamage;
        public Texture2D icon;
    }
}
