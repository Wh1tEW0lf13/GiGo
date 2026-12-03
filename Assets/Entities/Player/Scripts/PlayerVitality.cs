using UI.Scripts;
using UnityEngine;

namespace Entities.Player.Scripts
{
    public class PlayerVitality : EntitiesVitality
    {
        [Header("Vitality")]
        [SerializeField] private float maxFood;
        [SerializeField] private float maxWater;
        [SerializeField] private float food;
        [SerializeField] private float water;
        [SerializeField] private float healthDepletionRate = 1f;
        [SerializeField] private float foodDepletionRate = 0.1f;
        [SerializeField] private float waterDepletionRate = 0.2f;
        
        

        private void Awake()
        {
            food = maxFood;
            water = maxWater;
        }
        
        private void Update()
        {
            food -= foodDepletionRate * Time.deltaTime; 
            food = Mathf.Clamp(food, 0, maxFood);
            
            VitalityBarScript.Instance.ChangeFood((food/maxFood)*100);
            
            water -= waterDepletionRate * Time.deltaTime;
            water = Mathf.Clamp(water, 0, maxWater);
                
            VitalityBarScript.Instance.ChangeWater((water/maxWater)*100);
            
            if (food <= 0 || water <= 0)
            {
                currentHealth -= healthDepletionRate * Time.deltaTime;
                currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
                
                VitalityBarScript.Instance.ChangeHealth(currentHealth);
                
                IsDead();
            }
        }
        
        public void ConsumeFood(float ateFood, float drankWater)
        {
            food += ateFood;
            food = Mathf.Clamp(food, 0, maxFood);
            
            VitalityBarScript.Instance.ChangeFood((food/maxFood)*100);
            
            water += drankWater;
            water = Mathf.Clamp(water, 0, maxWater);
            
            VitalityBarScript.Instance.ChangeWater((water/maxWater)*100);
        }
    }
}