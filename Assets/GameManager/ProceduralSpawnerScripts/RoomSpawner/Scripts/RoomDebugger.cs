using System.Collections.Generic;
using UnityEngine;

namespace GameManager.ProceduralSpawnerScripts.RoomSpawner.Scripts
{
    public class RoomDebugger : MonoBehaviour
    {
        private struct DebugBox
        {
            public Vector3 Position;
            public Vector3 Size;
            public Quaternion Rotation;
            public Color Color;
        }

        private List<DebugBox> _boxes = new List<DebugBox>();
        
        public void SavePositions(Vector3 pos, Vector3 size, Quaternion rot, Color color)
        {
            _boxes.Add(new DebugBox { Position = pos, Size = size, Rotation = rot,  Color = color });
        }

        private void OnDrawGizmos()
        {
            Matrix4x4 oldMatrix = Gizmos.matrix;

            foreach (var box in _boxes)
            {
                Gizmos.color = box.Color;
                Gizmos.matrix = Matrix4x4.TRS(box.Position, box.Rotation, Vector3.one);
                Gizmos.DrawCube(Vector3.zero, box.Size);
            }

            Gizmos.matrix = oldMatrix;
        }
    }
}
