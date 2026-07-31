using System;
using System.Collections.Generic;
using UnityEngine;

namespace World.Settings.RoomSettings
{
    public class ConnectorAvailability : MonoBehaviour
    {
        public List<Vector3> connectorPlacement = new List<Vector3>();

        private void Awake()
        {
            foreach (var child in transform.GetComponentsInChildren<Transform>())
            {
                if(child == transform)
                    continue;
                
                connectorPlacement.Add(child.transform.position);
            }
        }
    }
}
