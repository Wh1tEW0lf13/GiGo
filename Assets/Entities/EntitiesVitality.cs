using UnityEngine;
using UnityEngine.SceneManagement;


namespace Entities
{
    public abstract class EntitiesVitality : MonoBehaviour
    {
        [SerializeField] protected float maxHealth = 100f;
        public float currentHealth;
        
        private void Start()
        {
            currentHealth = maxHealth;
        }

        protected void IsDead()
        {
            if(currentHealth <= 0)
            {
                var currentScene = SceneManager.GetActiveScene();
                SceneManager.LoadScene(currentScene.name);
            }
        }
    }
}
