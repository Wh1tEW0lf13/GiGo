using System.Collections.Generic;
using UnityEngine;

namespace GameManager.ProceduralSpawnerScripts.ItemsSpawner.Scripts
{
    public class SpawnerPointsLoader : MonoBehaviour
    {
        public List<Vector3> LoadSpawnerPoints()
        {
            var spawnerPointsList = new List<Vector3>();
            
            foreach (var spawnerPoint in transform.GetComponentsInChildren<Transform>())
            {
                if(spawnerPoint == transform)
                    continue;
                
                spawnerPointsList.Add(spawnerPoint.transform.position);
            }
            return spawnerPointsList;
        }
    }
}
