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
                var actualRoomConnectorComponent = actualRoom.GetComponentInChildren<ConnectorAvailability>();
                var actualConnectors =  actualRoomConnectorComponent.connector; //Available positions to insert a new room
                var availablePosition = actualRoomConnectorComponent.isConnectorAvailable;
                
                actualRoomConnectorComponent.DisableTrigger();
                
                while (actualConnectors.Count > 0)
                {
                    if (_roomsNumber <= 0)
                        break;

                    var connector = GetConnector(ref actualConnectors, ref availablePosition);  //Picking one available connector from the list of connectors
                    var oldConnectorPosition = connector.transform.position;
                    var oldConnectorRotation = connector.transform.eulerAngles.y;
                    
                    var chosenPrefab = roomsPrefabs[GetRandomIndex(numberOfPrefabs)];  //Picking position from another connector
                    
                    var newRoom = Instantiate(chosenPrefab, oldConnectorPosition, Quaternion.Euler(0,0,0)); //
                    var newRoomComponent = newRoom.GetComponentInChildren<ConnectorAvailability>();              //
                    var newRoomAvailablePositions = newRoomComponent.isConnectorAvailable;              // Arrangement position and rotation of new room
                    var newRoomListOfConnectors = newRoomComponent.connector;                                    //
                    
                    var secondConnector = GetConnector(ref newRoomListOfConnectors,
                        ref newRoomAvailablePositions);
                    var secondConnectorPosition =  secondConnector.transform.position;
                    var secondConnectorRotation = secondConnector.transform.eulerAngles.y;

                    var newAngleRotation = oldConnectorRotation + 180 - secondConnectorRotation;
                    
                    newRoom.name = "Room" + roomsIndexName;
                    roomsIndexName++;
                    
                    newRoom.transform.position += oldConnectorPosition - secondConnectorPosition;
                    newRoom.transform.RotateAround(oldConnectorPosition, Vector3.up, newAngleRotation); //TODO Ogarnąć dlaczego inne prefuby się nie rotują poprawnie
                    newRoomComponent.UpdateConnectorPlacement();
                    
                    _queueForRooms.Enqueue(newRoom);
                    _roomsNumber--;
                }
            }

            foreach (var room in _queueForRooms)
            {
                room.GetComponentInChildren<ConnectorAvailability>().DisableTrigger();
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

        private static GameObject GetConnector(ref List<GameObject> con, ref List<bool> isConnectorAvailable)
        {
            var chosenPos = Random.Range(0, con.Count);
            var pos = con[chosenPos];
            con.RemoveAt(chosenPos);
            isConnectorAvailable[chosenPos] = false;
            
            return pos;
        }
    }
}
