using System;
using UI.Scripts;
using UnityEngine;

namespace Entities
{
    public abstract class EntitiesVitality : MonoBehaviour
    {
        [SerializeField] protected float maxHealth = 100f;
        public float currentHealth;
        [SerializeField] protected float maxStamina = 100f;
        
        private void Start()
        {
            currentHealth = maxHealth;
        }

        protected void CheckHealth()
        {
            VitalityBarScript.Instance.ChangeHealth(currentHealth);
            if(currentHealth <= 0)
            {
                Debug.Log($"{gameObject.name} has died.");
            }
        }
    }
}
