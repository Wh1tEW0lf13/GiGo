using System;
using System.Collections.Generic;
using UnityEngine;

namespace World.Settings.RoomSettings
{
    public class ConnectorAvailability : MonoBehaviour
    {
        public List<Vector3> connectorPlacement = new List<Vector3>();
        public List<bool> isConnectorAvailable = new List<bool>();

        private void Awake()
        {
            foreach (var child in transform.GetComponentsInChildren<Transform>())
            {
                if(child == transform)
                    continue;
                
                isConnectorAvailable.Add(true);
                connectorPlacement.Add(child.transform.position);
            }
        }
        
        public void UpdateConnectorPlacement()
        {
            var newConnectorPlacement = new List<Vector3>();
            var index = 0;
            foreach (var child in transform.GetComponentsInChildren<Transform>())
            {
                if (child == transform)
                    continue;
                if(isConnectorAvailable[index])
                    newConnectorPlacement.Add(child.transform.position);
                index++;
            }
            connectorPlacement = newConnectorPlacement;
        }
    }
}
