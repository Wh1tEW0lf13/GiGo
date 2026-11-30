using UnityEngine;

namespace GameManager.ProceduralSpawnerScripts.RoomSpawner.Scripts
{
    public class ValuablesGizmos : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            foreach (Transform child in transform)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(child.position,0.1f);
            }
        }
    }
}
