using System;
using UnityEngine;

namespace Entities
{
    public abstract class EntitiesVitality : MonoBehaviour
    {
        [SerializeField] protected float maxHealth = 100f;
        public float currentHealth;
        [SerializeField] protected float maxStamina = 100f;
        public float currentStamina;
        
        private void Start()
        {
            currentHealth = maxHealth;
            currentStamina = maxStamina;
        }

        protected void Die()
        {
            if(currentHealth <= 0)
            {
                Debug.Log($"{gameObject.name} has died.");
            }
        }

        protected void StaminaRecovery(float multiplier)
        {
            if (currentStamina <= maxHealth)
            {
                currentStamina += 1f * multiplier * Time.deltaTime;
            }
        }
        
        protected bool UseStamina(float multiplier)
        {
            if (!(currentStamina > 0)) return false;
            multiplier -= multiplier * Time.deltaTime;
            return true;
        }
    }
}
