using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GameManager.ProceduralSpawnerScripts.ItemsSpawner.Scripts
{
    public class SpawnValuables : MonoBehaviour
    {
        public static void PlaceValuables(int numberOfValuables, string valuableTag, List<GameObject> allValuablePrefabs, int seed, bool randomSeed)
        {
            if(!randomSeed)
                Random.InitState(seed);
            
            var valuablesPoints = GameObject.FindGameObjectsWithTag(valuableTag);
            Debug.Log(valuablesPoints.Length);
            var valuablesSpawnerPoints = new List<Vector3>();
            
            foreach (var spawnerPoint in valuablesPoints)
            {
                valuablesSpawnerPoints.AddRange(spawnerPoint.GetComponent<SpawnerPointsLoader>().LoadSpawnerPoints());
            }
            Debug.Log(valuablesSpawnerPoints.Count);
            
            numberOfValuables = numberOfValuables > valuablesSpawnerPoints.Count ? valuablesSpawnerPoints.Count : numberOfValuables;
            
            while (numberOfValuables > 0)
            {
                Debug.Log(numberOfValuables);
                var randomPrefabIndex =  Random.Range(0, allValuablePrefabs.Count);
                var randomPrefab =  allValuablePrefabs[randomPrefabIndex];
                
                var randomSpawnerIndex = Random.Range(0, valuablesSpawnerPoints.Count);
                var randomSpawnerPoint = valuablesSpawnerPoints[randomSpawnerIndex];
                valuablesSpawnerPoints.RemoveAt(randomSpawnerIndex);
                
                var spawnPositionCorrection = CorrectItemPosition(randomPrefab);    //We need to correct position of an object upwards from half its height
                var spawnerPosition = new Vector3(randomSpawnerPoint.x, randomSpawnerPoint.y + spawnPositionCorrection, randomSpawnerPoint.z);
                
                Instantiate(randomPrefab, spawnerPosition, randomPrefab.transform.rotation);
                numberOfValuables--;
            }
        }

        private static float CorrectItemPosition(GameObject item)
        {
            var colliders = item.GetComponentsInChildren<Collider>();
            var height = 0f;
            
            foreach (var collider in colliders)
            {
                switch (collider)
                {
                    case BoxCollider boxCollider:
                        height += boxCollider.size.y;
                        break;
                    case CapsuleCollider capsuleCollider:
                        height += capsuleCollider.height;
                        break;
                }
            }
            return height / 2;
        }
    }
}
