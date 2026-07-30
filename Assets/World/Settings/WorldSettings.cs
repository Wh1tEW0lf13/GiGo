using System;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace World.Settings
{
    public class WorldSettings : MonoBehaviour
    {
        private NavMeshSurface _mesh;
        [SerializeField] private int numberOfRooms;

        private void Start()
        {
            var allRooms = LoadRooms();
            RoomPlacer.PlaceRooms(numberOfRooms, allRooms);
        }

        private static GameObject[] LoadRooms() //Pick all available rooms prefab
        {
            var rooms = Resources.LoadAll<GameObject>("Rooms");

            foreach (var room in rooms)
            {
                Debug.Log(room.name + " - loaded");
            }
            
            return rooms;
        }
    }
}
