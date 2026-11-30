using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace GameManager.ProceduralSpawnerScripts.ItemsSpawner.Scripts
{
    public class SpawnValuables : MonoBehaviour
    {
        private static int _yieldTimer = 50;
        public static IEnumerator PlaceValuables(int numberOfValuables, List<Vector3> itemsSpawnPoints, List<GameObject> allValuablePrefabs, int seed, bool randomSeed)
        {
            var stopwatch = Stopwatch.StartNew();
            var rng = randomSeed ? new System.Random() : new System.Random(seed);
            var i = 0;
            
            numberOfValuables = numberOfValuables > itemsSpawnPoints.Count ? itemsSpawnPoints.Count : numberOfValuables;
            
            while (numberOfValuables > 0)
            {
                var randomPrefabIndex =  rng.Next(0, allValuablePrefabs.Count);
                var randomPrefab =  allValuablePrefabs[randomPrefabIndex];
                
                var randomSpawnerIndex = rng.Next(0, itemsSpawnPoints.Count);
                var randomSpawnerPoint = itemsSpawnPoints[randomSpawnerIndex];
                itemsSpawnPoints.RemoveAt(randomSpawnerIndex);
                
                var spawnPositionCorrection = CorrectItemPosition(randomPrefab);    //We need to correct position of an object upwards from half its height
                var spawnerPosition = new Vector3(randomSpawnerPoint.x, randomSpawnerPoint.y + spawnPositionCorrection, randomSpawnerPoint.z);
                
                Instantiate(randomPrefab, spawnerPosition, randomPrefab.transform.rotation);
                numberOfValuables--;
            }
            
            stopwatch.Stop();
            i++;
            if (i > _yieldTimer)
            {
                i = 0;
                yield return null;
            }
        }

        private static float CorrectItemPosition(GameObject item)
        {
            var colliders = item.GetComponentsInChildren<Collider>();
            var height = 0f;
            
            foreach (var collider in colliders)
            {
                var scale = collider.transform.localScale.y;
                switch (collider)
                {
                    case BoxCollider boxCollider:
                        height += boxCollider.size.y * scale;
                        break;
                    case CapsuleCollider capsuleCollider:
                        height += capsuleCollider.height * scale;
                        break;
                }
            }
            return height / 2;
        }
    }
}
