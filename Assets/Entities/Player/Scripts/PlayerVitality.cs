using UnityEngine;

namespace Entities.Player.Scripts
{
    public class PlayerVitality : EntitiesVitality
    {
        public float food = 100f;
        public float water = 100f;
        private float _foodDepletionRate = 0.1f;
        private float _waterDepletionRate = 0.2f;
        
         private void Update()
         {
             StaminaRecovery(10f);
             food -= _foodDepletionRate * Time.deltaTime;
             water -= _waterDepletionRate * Time.deltaTime;
             if (food <= 0 || water <= 0)
             {
                 currentHealth -= 0.1f * Time.deltaTime;
             }
             
         }

    }
}
