using System;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using World.Settings.RoomSettings;

namespace World.Settings
{
    public class WorldSettings : MonoBehaviour
    {
        private NavMeshSurface _mesh;
        [SerializeField] private int numberOfRooms;
        [SerializeField] private int seed;
        [SerializeField] private bool randomSeed;
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private LayerMask roomLayerMask;

        private void Start()
        {
            var allRooms = LoadRooms();
            RoomPlacer.PlaceRooms(numberOfRooms, allRooms, seed,  randomSeed,  roomLayerMask);
            
            _mesh = GetComponent<NavMeshSurface>(); 
            _mesh.BuildNavMesh();
            
            Instantiate(playerPrefab, transform.position + new Vector3(0,1,0), transform.rotation);
        }

        private static List<GameObject> LoadRooms() //Pick all available rooms prefab
        {
            var rooms = Resources.LoadAll<GameObject>("Rooms");
            var listOfRooms = new List<GameObject>();
            
            foreach (var room in rooms)
            {
                listOfRooms.Add(room);    
                Debug.Log(room.name + " - loaded");
            }
            
            return listOfRooms;
        }
    }
}