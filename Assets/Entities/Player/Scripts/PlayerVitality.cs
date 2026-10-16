using UI.Scripts;
using UnityEngine;
using UnityEngine.Serialization;

namespace Entities.Player.Scripts
{
    public class PlayerVitality : EntitiesVitality
    {
        [SerializeField] private float maxFood;
        [SerializeField] private float maxWater;
        [SerializeField] private float _food;
        [SerializeField] private float _water;
        private float _foodDepletionRate = 0.1f;
        private float _waterDepletionRate = 0.2f;

        private void Start()
        {
            _food = maxFood;
            _water = maxWater;
        }
        
        private void Update()
        {
            _food -= _foodDepletionRate * Time.deltaTime;
            VitalityBarScript.Instance.ChangeFood((_food/maxFood)*100);
            
            _water -= _waterDepletionRate * Time.deltaTime;
            VitalityBarScript.Instance.ChangeWater((_water/maxWater)*100);
            
            if (_food <= 0 || _water <= 0)
            {
                currentHealth -= 0.1f * Time.deltaTime;
                CheckHealth();
            }
        }
        
        protected void ConsumeFood(float food, float water)
        {
            _food += food;
            if (food > maxFood)
            {
                food = maxFood;
            }
            VitalityBarScript.Instance.ChangeFood((food/maxFood)*100);
            
            _water += water;
            if (water > maxWater)
            {
                water = maxWater;
            }
            VitalityBarScript.Instance.ChangeWater((water/maxWater)*100);
        }
    }
}