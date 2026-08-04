using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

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
            
            var numberOfPrefabs = roomsPrefabs.Count;
            _roomsNumber = numberOfRooms;
            
            PlaceFirstRoom(roomsPrefabs, numberOfPrefabs); 
            _roomsNumber--;
            var roomsIndexName = 1;
            //Placing all rooms
            while(_roomsNumber > 0) {
                var actualRoom = _queueForRooms.Dequeue();
                var connectorPlacement =  actualRoom.GetComponentInChildren<ConnectorAvailability>().connectorPlacement; //Available positions to insert a new room
                var availablePosition = actualRoom.GetComponentInChildren<ConnectorAvailability>().isConnectorAvailable;
                
                while (connectorPlacement.Count > 0)
                {
                    if (_roomsNumber <= 0)
                        break;
                    
                    var position = GetConnectorPosition(ref connectorPlacement, ref actualRoom, ref availablePosition);
                    var chosenPrefab = roomsPrefabs[GetRandomIndex(numberOfPrefabs)];  //Pick position from another connector
                    
                    var newRoom = Instantiate(chosenPrefab, position, GetRandomRotation());
                    var newRoomAvailablePositions = newRoom.GetComponentInChildren<ConnectorAvailability>().isConnectorAvailable;
                    var newRoomListOfConnectors = newRoom.GetComponentInChildren<ConnectorAvailability>().connectorPlacement;
                    
                    var secondConnectorPosition = GetConnectorPosition(ref newRoomListOfConnectors, ref newRoom,
                        ref newRoomAvailablePositions);
                    
                    newRoom.name = "Room" + roomsIndexName;
                    roomsIndexName++;
                    
                    newRoom.transform.position += position - secondConnectorPosition;
                    newRoom.GetComponentInChildren<ConnectorAvailability>().UpdateConnectorPlacement();
                    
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

        private static Vector3 GetConnectorPosition(ref List<Vector3> positions, ref GameObject connector, ref List<bool> isConnectorAvailable)
        {
            var chosenPos = Random.Range(0, positions.Count);
            var pos = positions[chosenPos];
            positions.RemoveAt(chosenPos);
            isConnectorAvailable[chosenPos] = false;
            return pos;
        }
    }
}
