using Items.Scripts;
using UnityEngine;
using UnityEngine.InputSystem;


namespace Entities.Player.Scripts
{
    public class PlayerFightScript : MonoBehaviour
    {
        public static void Hit(GameObject hitObject, int damage)
        {
            if (hitObject.layer == LayerMask.NameToLayer("Pickable"))
            {
                var item = hitObject.GetComponent<ValuablesScript>().InventoryItem;
                item.ItemHp -= damage;
                if (item.ItemHp <= 0)
                {
                    Destroy(hitObject);
                }
            }
        }
    }
}
