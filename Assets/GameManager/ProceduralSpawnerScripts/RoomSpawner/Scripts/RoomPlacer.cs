using System.Collections.Generic;
using GameManager.Settings;
using UnityEngine;
using World.ProceduralSpawner.RoomSpawner;
using World.Settings.RoomSettings;
using Random = UnityEngine.Random;

namespace GameManager.ProceduralSpawnerScripts.RoomSpawner.Scripts
{
    public class RoomPlacer : WorldSettings
    {
        private static Vector3 _debugBoxCenter;
        private static Vector3 _debugBoxWidth;
        private static Vector3 _debugBoxHeight;
        private static Quaternion _debugBoxRotation;
        
        private static int _roomsNumber;
        private static Queue<GameObject> _queueForRooms = new Queue<GameObject>();
        private static RoomDebugger _roomDebugger;
        
        public static void PlaceRooms(int numberOfRooms, List<GameObject> roomsPrefabs, int seed, bool randomSeed,
            LayerMask roomLayerMask, ref List<Vector3> itemsSpawnerPoints, string valuableSpawnerTag)
        {
            if(!randomSeed)
                Random.InitState(seed);
            
            _roomDebugger = GameObject.FindWithTag("Debug").GetComponent<RoomDebugger>();
            
            var numberOfPrefabs = roomsPrefabs.Count;
            _roomsNumber = numberOfRooms;
            
            _queueForRooms.Enqueue(PlaceFirstRoom(roomsPrefabs, numberOfPrefabs)); 
            _roomsNumber--;
            var roomsIndexName = 1;
            //Placing all rooms
            while(_roomsNumber > 0 && _queueForRooms.Count > 0) {
                var actualRoom = _queueForRooms.Dequeue();
                var actualRoomConnectorComponent = actualRoom.GetComponentInChildren<ConnectorAvailability>();
                
                while (actualRoomConnectorComponent.ConnectorCount() > 0)
                {
                    if (_roomsNumber <= 0)
                        break;

                    var indexOfFirstConnector = Random.Range(0, actualRoomConnectorComponent.ConnectorCount());
                    var connector = actualRoomConnectorComponent.GetConnector(indexOfFirstConnector);  //Picking one available connector from the list of connectors
                    actualRoomConnectorComponent.RemoveConnector(indexOfFirstConnector);
                    var oldConnectorTransform = connector.transform;
                    
                    var chosenPrefab = roomsPrefabs[GetRandomIndex(numberOfPrefabs)];  //Picking position from another connector
                    var prefabConnectorComponent = chosenPrefab.GetComponentInChildren<ConnectorAvailability>(); 
                    var indexOfSecondConnector = Random.Range(0, prefabConnectorComponent.ConnectorCount());
                    var targetPrefabConnector = prefabConnectorComponent.GetConnector(indexOfSecondConnector);
                    var newConnectorTransform = targetPrefabConnector.transform;
                    
                    var newAngleRotation = oldConnectorTransform.eulerAngles.y + 180 - newConnectorTransform.localEulerAngles.y;
                    var newRoomRotation = Quaternion.Euler(0, newAngleRotation, 0); //Rotating room
                    
                    var newRoomPosition = newConnectorTransform.position - chosenPrefab.transform.position;
                    var newRoomRotatedOffset = newRoomRotation * newRoomPosition;
                    var newRoomPositionOffset = oldConnectorTransform.position - newRoomRotatedOffset;  //Setting room position
                    
                    if (AvailableSpace(chosenPrefab , newRoomPositionOffset,
                    newRoomRotation, roomLayerMask)) 
                        continue;
                    
                    var newRoom = Instantiate(chosenPrefab, newRoomPositionOffset, newRoomRotation); //
                    var newRoomComponent = newRoom.GetComponentInChildren<ConnectorAvailability>();              //// Arrangement position and rotation of new room//
                    newRoomComponent.RemoveConnector(indexOfSecondConnector);
                    
                    itemsSpawnerPoints.AddRange(LoadItemsSpawnerPoints(newRoom, valuableSpawnerTag));
                    
                    newRoom.name = "Room" + roomsIndexName;
                    roomsIndexName++;
                    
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
        
        private static bool AvailableSpace(GameObject roomPrefab, Vector3 connectorPos, Quaternion connectorRot, LayerMask mask)
        {
            var colliders = roomPrefab.GetComponentsInChildren<BoxCollider>();
            
            foreach (var collider in colliders)
            {
                var centerInPrefab = collider.transform.TransformPoint(collider.center);
                var localCenterOffset = roomPrefab.transform.InverseTransformPoint(centerInPrefab);
                localCenterOffset = Vector3.Scale(localCenterOffset, roomPrefab.transform.localScale);
                var centerGlobal = connectorPos + connectorRot * localCenterOffset;

                var localRotation = Quaternion.Inverse(roomPrefab.transform.rotation) * collider.transform.rotation;
                var globalRotation = connectorRot * localRotation;
                
                var scaledSize = Vector3.Scale(collider.size, collider.transform.lossyScale);
                
                var halfExtents = (scaledSize / 2f) * 0.99f;
                
                if (Physics.CheckBox(centerGlobal, halfExtents, globalRotation, mask))
                {
                    _roomDebugger.SavePositions(centerGlobal, scaledSize, globalRotation, new Color(1f, 0f, 0f, 0.5f));
                    return true;
                }
                _roomDebugger.SavePositions(centerGlobal, scaledSize, globalRotation, new Color(0f, 1f, 0f, 0.5f));
            }
            return false;
        }

        private static List<Vector3> LoadItemsSpawnerPoints(GameObject room, string tag)
        {
            var list = new List<Vector3>();
            foreach (var child in room.transform.GetComponentsInChildren<Transform>())
            {
                if (!child.gameObject.CompareTag(tag)) continue;
                
                foreach (var spawner in child.GetComponentsInChildren<Transform>())
                {
                    if(spawner == child.transform)
                        continue;
                        
                    list.Add(spawner.position);
                }
                return list;
            }
            return list;
        }
    }
}
