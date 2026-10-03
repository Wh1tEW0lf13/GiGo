using System.Collections.Generic;
using GameManager.ProceduralSpawnerScripts.ItemsSpawner;
using GameManager.ProceduralSpawnerScripts.ItemsSpawner.Scripts;
using GameManager.ProceduralSpawnerScripts.RoomSpawner.Scripts;
using Unity.AI.Navigation;
using UnityEditor.UIElements;
using UnityEngine;

namespace GameManager.Settings
{
    public class WorldSettings : MonoBehaviour
    {
        private NavMeshSurface _mesh;
        
        [Header("World Settings")]
        [SerializeField] protected int numberOfRooms;
        [SerializeField] private int seed;
        [SerializeField] private bool randomSeed;
        [SerializeField] private int numberOfValuables;
        [SerializeField] private string valuableTag;
        [SerializeField] private LayerMask roomLayerMask;
        
        [Header("Player Start Settings")]
        [SerializeField] private GameObject playerPrefab;

        [Header("Environment Settings")] 
        [SerializeField] private GameObject lightObject;
        [SerializeField] private float dayTime;
        
        private void Start()
        {
            lightObject.transform.rotation = Quaternion.Euler(dayTime, 0f, 0f);
            Debug.Log("Daytime set");
            
            var itemsSpawnerPoints = new List<Vector3>();
            
            var allRooms = LoadRooms();
            RoomPlacer.PlaceRooms(numberOfRooms, allRooms, seed,  randomSeed,  roomLayerMask, ref itemsSpawnerPoints, valuableTag);
            Debug.Log("All rooms placed");
            
            _mesh = GetComponent<NavMeshSurface>(); 
            _mesh.BuildNavMesh();
            Debug.Log("Mesh built");
            
            var allValuables = LoadValuables();
            SpawnValuables.PlaceValuables(numberOfValuables, itemsSpawnerPoints, allValuables, seed, randomSeed);
            
            Instantiate(playerPrefab, transform.position + new Vector3(0,1,0), transform.rotation);
        }

        private List<GameObject> LoadValuables()
        {
            return new List<GameObject>(Resources.LoadAll<GameObject>("Valuables"));
        }

        private List<GameObject> LoadRooms() //Pick all available rooms prefab
        {
            return new List<GameObject>(Resources.LoadAll<GameObject>("Rooms"));
        }
        // In the future, delete resources. (Napisać w pracy o innych możliwościach)
    }
}