using System.Collections.Generic;
using UnityEngine;

namespace World.Settings.RoomSettings
{
    public class RoomPlacer : MonoBehaviour
    {
        private static int _roomsNumber;
        private static Queue<GameObject> _queueForRooms = new Queue<GameObject>();
        public static void PlaceRooms(int numberOfRooms, List<GameObject> roomsPrefabs, int seed, bool randomSeed)
        {
            if(!randomSeed)
                Random.InitState(seed);
            
            _roomsNumber = numberOfRooms;
            if(_roomsNumber > roomsPrefabs.Count)
                _roomsNumber = roomsPrefabs.Count;
            
            PlaceFirstRoom(roomsPrefabs, _roomsNumber); 
            _roomsNumber--;
            var roomsIndexName = 1;
            //Placing all rooms
            while(_roomsNumber > 0) {
                var actualRoom = _queueForRooms.Dequeue();
                var availablePositions =  actualRoom.GetComponentInChildren<ConnectorAvailability>().connectorPlacement; //Available positions to insert a new room
                
                while (availablePositions.Count > 0)
                {
                    if (_roomsNumber <= 0)
                        break;
                    
                    var position = GetConnectorPosition(availablePositions);
                    availablePositions.Remove(position);

                    var chosenPrefab = roomsPrefabs[GetRandomIndex(_roomsNumber)];  //Pick position from another connector
                    
                    var newRoom = Instantiate(chosenPrefab, position, GetRandomRotation());
                    var secondConnectorPosition = GetConnectorPosition(newRoom.GetComponentInChildren<ConnectorAvailability>().connectorPlacement);
                    newRoom.name = "Room" + roomsIndexName;
                    roomsIndexName++;
                    newRoom.transform.position += position - secondConnectorPosition;
                    _queueForRooms.Enqueue(newRoom);
                    _roomsNumber--;
                }
            }
        }

        private static void PlaceFirstRoom(List<GameObject> roomsPrefabs, int roomsNumber)
        {
            var roomNumber = GetRandomIndex(roomsNumber);
            var room = roomsPrefabs[roomNumber];
            
            var rotation = GetRandomRotation();
            
            room = Instantiate(room, room.transform.position, rotation);
            room.name = "Room" + '0';
            
            _queueForRooms.Enqueue(room);
        }

        private static int GetRandomIndex(int max)
        {
            return Random.Range(0, max);
        }

        private static Quaternion GetRandomRotation()
        {
            return new Quaternion(0, Random.Range(0, 4) * 90, 0, 0);
        }

        private static Vector3 GetConnectorPosition(List<Vector3> positions)
        {
            var pos = positions[Random.Range(0, positions.Count)];
            positions.Remove(pos);
            return pos;
        }
    }
}
