using UnityEngine;
using UnityEngine.InputSystem;
using Valuables;
using Valuables.Scripts;


namespace Entities.Player.Scripts
{
    public class PlayerFightScript : MonoBehaviour
    {
        public static void Hit(GameObject hitObject, int damage)
        {
            if (hitObject.layer == LayerMask.NameToLayer("Pickable"))
            {
                hitObject.GetComponent<ValuablesScript>().hp -= damage;
                if (hitObject.GetComponent<ValuablesScript>().hp <= 0)
                {
                    Destroy(hitObject);
                }
            }
        }
    }
}
