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

        private void Start()
        {
            List<GameObject> allRooms = LoadRooms();
            RoomPlacer.PlaceRooms(numberOfRooms, allRooms, seed,  randomSeed);
            
            _mesh = GetComponent<NavMeshSurface>(); 
            _mesh.BuildNavMesh();
        }

        private static List<GameObject> LoadRooms() //Pick all available rooms prefab
        {
            var rooms = Resources.LoadAll<GameObject>("Rooms");
            List<GameObject> listOfRooms = new List<GameObject>();
            
            foreach (var room in rooms)
            {
                listOfRooms.Add(room);    
                Debug.Log(room.name + " - loaded");
            }
            
            return listOfRooms;
        }
    }
}