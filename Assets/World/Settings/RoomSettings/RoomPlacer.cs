using System.Collections.Generic;
using UnityEngine;

namespace World.Settings.RoomSettings
{
    public class RoomPlacer : MonoBehaviour
    {
        private static int _roomsNumber;
        [SerializeField] private static Queue<GameObject> _queueForRooms = new Queue<GameObject>();
        public static void PlaceRooms(int numberOfRooms, List<GameObject> roomsPrefabs)
        {
            _roomsNumber = numberOfRooms;
            if(_roomsNumber > roomsPrefabs.Count)
                _roomsNumber = roomsPrefabs.Count;
            
            PlaceFirstRoom(roomsPrefabs, _roomsNumber); 
            _roomsNumber--;
            //Placing all rooms
            while(_roomsNumber > 0) {
                var actualRoom = _queueForRooms.Dequeue();
                var availablePositions =  actualRoom.GetComponentInChildren<ConnectorAvailability>().connectorPlacement; //Available positions to insert a new room
                
                while (availablePositions.Count > 0)
                {
                    if (_roomsNumber <= 0)
                        break;
                    
                    var position = availablePositions[Random.Range(0, availablePositions.Count)];
                    availablePositions.Remove(position);
                    
                    Instantiate(roomsPrefabs[DrawPrefab(_roomsNumber)], position, GetRandomRotation());
                    _roomsNumber--;
                }
            }
        }

        private static void PlaceFirstRoom(List<GameObject> roomsPrefabs, int roomsNumber)
        {
            var roomNumber = DrawPrefab(roomsNumber);
            var room = roomsPrefabs[roomNumber];
            
            var rotation = GetRandomRotation();
            
            room = Instantiate(room, room.transform.position, rotation);
            room.name = "Room" + '0';
            
            roomsPrefabs.Remove(room);
            _queueForRooms.Enqueue(room);
        }

        private static int DrawPrefab(int max)
        {
            return Random.Range(0, max);
        }

        private static Quaternion GetRandomRotation()
        {
            return new Quaternion(0, Random.Range(0, 4) * 90, 0, 0);
        }
        
    }
}
