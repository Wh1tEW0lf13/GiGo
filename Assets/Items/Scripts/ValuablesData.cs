using UnityEngine;

namespace Items.Scripts
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Valuables")]
    public class ValuablesData : ScriptableObject
    {
        public string ItemName;
        public int ItemValue;
        public int ItemHp;
        public  float ItemWeight;
        public GameObject ItemObject;
        public int DamageMultiply;
        public Texture2D Icon;
    }
}
