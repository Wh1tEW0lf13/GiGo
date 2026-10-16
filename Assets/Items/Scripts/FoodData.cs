using UnityEngine;

namespace Items.Scripts
{
    [CreateAssetMenu(fileName = "NewFood", menuName = "Food")]
    public class FoodData : ScriptableObject
    {
        public int water;
        public int food;
        //public List<> effect;
    }
}
