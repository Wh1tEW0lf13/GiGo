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
        public bool staminaRecoveryDelay = false;
        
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
            if (currentStamina <= maxStamina)
            {
                currentStamina += 1f * multiplier * Time.deltaTime;
            }

            if (staminaRecoveryDelay && currentStamina > 20f)
            {
                staminaRecoveryDelay = false;
            }
        }
        
        public void UseStamina(float multiplier)
        {
            if(currentStamina > 0)
                currentStamina -= multiplier * Time.deltaTime;
            if (currentStamina < 0)
            {
                currentStamina = 0f;
                staminaRecoveryDelay = true;
            }
        }
    }
}
