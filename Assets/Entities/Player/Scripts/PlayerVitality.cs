using UI.Scripts;
using UnityEngine;
using UnityEngine.Serialization;

namespace Entities.Player.Scripts
{
    public class PlayerVitality : EntitiesVitality
    {
        [Header("Vitality")]
        [SerializeField] private float maxFood;
        [SerializeField] private float maxWater;
        [SerializeField] private float food;
        [SerializeField] private float water;
        private float _foodDepletionRate = 0.1f;
        private float _waterDepletionRate = 0.2f;

        private void Awake()
        {
            food = maxFood;
            water = maxWater;
        }
        
        private void Update()
        {
            food -= _foodDepletionRate * Time.deltaTime;
            VitalityBarScript.Instance.ChangeFood((food/maxFood)*100);
            
            water -= _waterDepletionRate * Time.deltaTime;
            VitalityBarScript.Instance.ChangeWater((water/maxWater)*100);
            
            if (food <= 0 || water <= 0)
            {
                currentHealth -= 0.1f * Time.deltaTime;
                CheckHealth();
            }
        }
        
        public void ConsumeFood(float ateFood, float drankWater)
        {
            food += ateFood;
            if (food > maxFood)
            {
                food = maxFood;
            }
            VitalityBarScript.Instance.ChangeFood((ateFood/maxFood)*100);
            
            water += drankWater;
            if (water > maxWater)
            {
                water = maxWater;
            }
            VitalityBarScript.Instance.ChangeWater((water/maxWater)*100);
        }
    }
}