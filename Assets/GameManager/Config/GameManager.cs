using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using GameManager.ProceduralSpawnerScripts.ItemsSpawner.Scripts;
using GameManager.ProceduralSpawnerScripts.RoomSpawner;
using Unity.AI.Navigation;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GameManager.Config
{
    public class GameManager : MonoBehaviour
    {
        private NavMeshSurface _mesh;
        private Vector3 _playerSpawnPoint;
        
        [Header("World Settings")]
        [SerializeField] protected int numberOfRooms;
        [SerializeField] private int seed;
        [SerializeField] private bool randomSeed;
        [SerializeField] private int numberOfValuables;
        [SerializeField] private string valuableSpawnerTag;
        [SerializeField] private LayerMask roomLayerMask;
        [SerializeField] protected GameObject door;
        
        [Header("Player Start Settings")]
        [SerializeField] private GameObject playerPrefab;

        [Header("Environment Settings")] 
        [SerializeField] private GameObject lightObject;
        [SerializeField] private float dayTime;
        
        private IEnumerator Start()
        {
            var itemsSpawnerPoints = new List<Vector3>();
            var stopwatch = Stopwatch.StartNew();
            var allRooms = LoadRooms();
            var allValuables = LoadValuables();
            stopwatch.Stop();
            
            lightObject.transform.rotation = Quaternion.Euler(dayTime, 0f, 0f);
            Debug.Log("Daytime set");
            
            Instantiate(playerPrefab, transform.position + new Vector3(0,1,2), transform.rotation);
            
            yield return StartCoroutine(RoomPlacer.PlaceRooms(numberOfRooms, allRooms, seed,  randomSeed,  roomLayerMask, itemsSpawnerPoints, valuableSpawnerTag, door));
            Debug.Log("All rooms placed");
            
            //_mesh = GetComponent<NavMeshSurface>(); 
            //_mesh.BuildNavMesh();
            Debug.Log("Mesh built");
            
            yield return StartCoroutine(SpawnValuables.PlaceValuables(numberOfValuables, itemsSpawnerPoints, allValuables, seed, randomSeed));
            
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