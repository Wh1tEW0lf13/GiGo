using System.Collections.Generic;
using UnityEngine;

namespace GameManager.ProceduralSpawnerScripts.RoomSpawner.Scripts
{
    
    public class ConnectorAvailability : MonoBehaviour
    {
        [SerializeField] private List<GameObject> connector;

        public GameObject GetConnector(int connectorIndex)
        {
            return connector[connectorIndex];
        }

        public void RemoveConnector(int connectorIndex)
        {
            connector.RemoveAt(connectorIndex);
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
