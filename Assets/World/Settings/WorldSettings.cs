using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace World.Settings
{
    public class WorldSettings : MonoBehaviour
    {
        private NavMeshSurface _mesh;
        void Awake()
        {
            _mesh = GetComponent<NavMeshSurface>(); 
            _mesh.BuildNavMesh();
        }

    }
}
