using System.Collections.Generic;
using UnityEngine;

namespace World.Settings.RoomSettings
{
    public class RoomDebugger : MonoBehaviour
    {
        private List<Vector3> _roomCheckPositions = new List<Vector3>();
        private List<Vector3> _roomCheckSizes = new List<Vector3>();
        private void OnDrawGizmos()
        {
            if (_roomCheckPositions == null || _roomCheckSizes == null) return;

            // 2. Pobieramy długość krótszej listy, żeby uniknąć błędu "IndexOutOfRangeException", 
            // gdybyśmy przez przypadek dodali pozycję, ale zapomnieli dodać rozmiaru.
            int count = Mathf.Min(_roomCheckPositions.Count, _roomCheckSizes.Count);

            for (int i = 0; i < count; i++)
            {
                // Ustawiamy kolor na półprzezroczysty czerwony
                Gizmos.color = new Color(1f, 0f, 0f, 0.5f);

                // Rysujemy wypełniony sześcian w zapisanej pozycji i o zapisanym rozmiarze
                Gizmos.DrawCube(_roomCheckPositions[i], _roomCheckSizes[i]);

                // Zmieniamy kolor na mocny czerwony dla krawędzi
                Gizmos.color = Color.red;

                // Rysujemy obramowanie, żeby lepiej widzieć kształt pudełka
                Gizmos.DrawWireCube(_roomCheckPositions[i], _roomCheckSizes[i]);
            }
        }
        
        public void SavePositions(Vector3 positions,  Vector3 sizes)
        {
            _roomCheckPositions.Add(positions);
            _roomCheckSizes.Add(sizes);
        }
    }
}
