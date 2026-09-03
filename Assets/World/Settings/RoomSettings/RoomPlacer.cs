using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace World.Settings.RoomSettings
{
    public class RoomPlacer : MonoBehaviour
    {
        private static Vector3 _debugBoxCenter;
        private static Vector3 _debugBoxWidth;
        private static Vector3 _debugBoxHeight;
        private static Quaternion _debugBoxRotation;
        
        private static int _roomsNumber;
        private static Queue<GameObject> _queueForRooms = new Queue<GameObject>();
        public static RoomDebugger RoomDebugger;
        
        public static void PlaceRooms(int numberOfRooms, List<GameObject> roomsPrefabs, int seed, bool randomSeed, LayerMask roomLayerMask)
        {
            if(!randomSeed)
                Random.InitState(seed);
            
            
            RoomDebugger = GameObject.FindWithTag("Debug").GetComponent<RoomDebugger>();
            
            var numberOfPrefabs = roomsPrefabs.Count;
            _roomsNumber = numberOfRooms;
            
            _queueForRooms.Enqueue(PlaceFirstRoom(roomsPrefabs, numberOfPrefabs)); 
            _roomsNumber--;
            var roomsIndexName = 1;
            //Placing all rooms
            while(_roomsNumber > 0) {
                var actualRoom = _queueForRooms.Dequeue();
                var actualRoomConnectorComponent = actualRoom.GetComponentInChildren<ConnectorAvailability>();
                
                while (actualRoomConnectorComponent.ConnectorCount() > 0)
                {
                    if (_roomsNumber <= 0)
                        break;

                    var connector = actualRoomConnectorComponent.GetConnector();  //Picking one available connector from the list of connectors
                    var oldConnectorPosition = connector.transform.position;
                    var oldConnectorRotation = connector.transform.eulerAngles.y;
                    
                    var chosenPrefab = roomsPrefabs[GetRandomIndex(numberOfPrefabs)];  //Picking position from another connector
                    var prefabConnectorComponent = chosenPrefab.GetComponentInChildren<ConnectorAvailability>(); 
                    var targetPrefabConnector = prefabConnectorComponent.GetConnector();
                    var newConnectorTransform = targetPrefabConnector.transform;
                    
                    var roomSize = chosenPrefab.GetComponent<RoomSize>();
                    //if (AvailableSpace(roomSize.width, roomSize.height , connector.transform.position,
                    //connector.transform.rotation, roomLayerMask))
                    //    continue;
                    
                    var newRoom = Instantiate(chosenPrefab, oldConnectorPosition, Quaternion.Euler(0,0,0)); //
                    var newRoomComponent = newRoom.GetComponentInChildren<ConnectorAvailability>();              //// Arrangement position and rotation of new room//
                    
                    var secondConnector = newRoomComponent.GetConnector();
                    var secondConnectorPosition =  secondConnector.transform.position;
                    Debug.Log(secondConnectorPosition);
                    var secondConnectorRotation = secondConnector.transform.eulerAngles.y;

                    var newAngleRotation = oldConnectorRotation + 180 - secondConnectorRotation;
                    
                    newRoom.name = "Room" + roomsIndexName;
                    roomsIndexName++;
                    
                    newRoom.transform.position += oldConnectorPosition - secondConnectorPosition;
                    newRoom.transform.RotateAround(oldConnectorPosition, Vector3.up, newAngleRotation);
                    newRoomComponent.UpdateConnectorPlacement();
                    
                    _queueForRooms.Enqueue(newRoom);
                    _roomsNumber--;
                }
            }
        }

        private static GameObject PlaceFirstRoom(List<GameObject> roomsPrefabs, int roomsNumber)
        {
            var roomNumber = GetRandomIndex(roomsNumber);
            var room = roomsPrefabs[roomNumber];
            
            var rotation = GetRandomRotation();
            
            room = Instantiate(room, room.transform.position, rotation);
            room.name = "Room" + '0';
            
            return room;
        }

        private static int GetRandomIndex(int max)
        {
            return Random.Range(0, max);
        }

        private static Quaternion GetRandomRotation()
        {
            return new Quaternion(0, Random.Range(0, 4) * 90, 0, 0);
        }
        
        private static bool AvailableSpace(int roomWidth, int roomHeight, Vector3 connectorPos, Quaternion connectorRot, LayerMask mask)
        {
            const float tolerance = 0.1f;
            var roomVectorSize = new Vector3(roomWidth - tolerance, 0.1f, roomHeight - tolerance);
            var centerPos = connectorRot * Vector3.forward;
            connectorPos += centerPos * (roomWidth / 2f);
            
            var isOccupied = Physics.CheckBox(connectorPos, roomVectorSize / 2f, connectorRot, mask);
            RoomDebugger.SavePositions(connectorPos, roomVectorSize);
            
            return isOccupied;
        }
    }
}
