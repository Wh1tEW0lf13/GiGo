using UnityEngine;

namespace GameManager.ProceduralSpawnerScripts.RoomSpawner.Scripts
{
    public class DoorGizmos : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            foreach (Transform child in transform)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(child.position,0.3f);
            }
        }
    }
}
