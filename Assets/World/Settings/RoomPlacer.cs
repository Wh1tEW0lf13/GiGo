using UnityEngine;

namespace World.Settings
{
    public class RoomPlacer : MonoBehaviour
    {
        private static int _roomsNumber;
        public static void PlaceRooms(int numberOfRooms, GameObject[] roomsPrefabs)
        {
            _roomsNumber = numberOfRooms;
            PlaceFirstRoom(roomsPrefabs);
            for (var i = 1; i < numberOfRooms; i++)
            {
                
            }
        }

        private static void PlaceFirstRoom(GameObject[] roomsPrefabs)
        {
            var roomNumber = Random.Range(0, roomsPrefabs.Length);
            var room = roomsPrefabs[roomNumber];
            
            var rotation = new Quaternion(0, Random.Range(0, 4)*90, 0,0);
            
            Instantiate(room, room.transform.position, rotation).name = "0 - Room";
        }
        
    }
}
