using System;
using System.Collections.Generic;
using UnityEngine;

namespace World.Settings
{
    public class DoorGizmos : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            foreach (Transform child in transform)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(child.position,0.3f);
            }
            
        }
    }
}
