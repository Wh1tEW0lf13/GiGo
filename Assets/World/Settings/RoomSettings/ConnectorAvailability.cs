using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace World.Settings.RoomSettings
{
    
    public class ConnectorAvailability : MonoBehaviour
    {
        [SerializeField] private GameObject mesh;
        [SerializeField] private List<GameObject> connector;
        [SerializeField] private List<bool> _connectorAvailable;
        
        public void UpdateConnectorPlacement()
        {
            var newConnectorPlacement = new List<GameObject>();
            var index = 0;
            foreach (var child in transform.GetComponentsInChildren<Transform>())
            {
                if (child == transform)
                    continue;
                
                if(!_connectorAvailable[index])
                {
                    index++;
                    continue;
                }
                newConnectorPlacement.Add(child.gameObject);
                index++;
            }
            connector = newConnectorPlacement;
        }

        public GameObject GetConnector(int connectorIndex)
        {
            return connector[connectorIndex];
        }

        public void RemoveConnector(int connectorIndex)
        {
            connector.RemoveAt(connectorIndex);
            _connectorAvailable[connectorIndex] = false;
        }

        public List<GameObject> GetListOfConnectors()
        {
            return connector;
        }

        public int ConnectorCount()
        {
            return connector.Count;
        }
    }
    
}
