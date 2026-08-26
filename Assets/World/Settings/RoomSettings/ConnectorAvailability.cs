using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace World.Settings.RoomSettings
{
    
    public class ConnectorAvailability : MonoBehaviour
    {
        [SerializeField] private GameObject mesh;
        public List<GameObject> connector = new List<GameObject>();
        public List<bool> isConnectorAvailable = new List<bool>();

        private void Awake()
        {
            foreach (var child in transform.GetComponentsInChildren<Transform>())
            {
                if(child == transform)
                    continue;
                
                isConnectorAvailable.Add(true);
                connector.Add(child.gameObject);
            }
        }
        
        public void UpdateConnectorPlacement()
        {
            var newConnectorPlacement = new List<GameObject>();
            var index = 0;
            foreach (var child in transform.GetComponentsInChildren<Transform>())
            {
                if (child == transform)
                    continue;
                if(isConnectorAvailable[index])
                    newConnectorPlacement.Add(child.gameObject);
                index++;
            }
            connector = newConnectorPlacement;
        }

        public void DisableTrigger()
        {
            mesh.GetComponent<CollisionController>().DisableTrigger();
        }
    }
    
}
