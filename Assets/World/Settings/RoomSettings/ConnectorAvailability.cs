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
        private List<bool> _connectorAvailable = new List<bool>();

        /*private void Awake()
        {
            foreach (var child in transform.GetComponentsInChildren<Transform>())
            {
                if(child == transform)
                    continue;
                
                connector.Add(child.gameObject);
                _connectorAvailable.Add(true);
            }
        }*/
        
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

        public GameObject GetConnector()
        {
            var chosenPos = Random.Range(0, connector.Count);
            var pos = connector[chosenPos];
            connector.RemoveAt(chosenPos);
            _connectorAvailable[chosenPos] = false;
            
            return pos;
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
