using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using GameManager.ProceduralSpawnerScripts.RoomSpawner.Scripts;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GameManager.ProceduralSpawnerScripts.RoomSpawner
{
    public class RoomPlacer : MonoBehaviour
    {
        private static Vector3 _debugBoxCenter;
        private static Vector3 _debugBoxWidth;
        private static Vector3 _debugBoxHeight;
        private static Quaternion _debugBoxRotation;
        
        private static int _roomsNumber;
        private static Queue<GameObject> _queueForRooms = new Queue<GameObject>();
        private static GameObject _doorPrefab;
        private static int _yieldTimer = 50;
        
        public static IEnumerator PlaceRooms(int numberOfRooms, List<GameObject> roomsPrefabs, int seed, bool randomSeed,
            LayerMask groundLayerMask, List<Vector3> itemsSpawnerPoints, string valuableSpawnerTag, GameObject doorPrefab)
        {
            var i = 0;
            var rng = randomSeed ? new System.Random() : new System.Random(seed);
            
            _doorPrefab = doorPrefab;
            _queueForRooms.Clear();
            
            var numberOfPrefabs = roomsPrefabs.Count;
            _roomsNumber = numberOfRooms;
            
            _queueForRooms.Enqueue(PlaceFirstRoom(roomsPrefabs)); 
            _roomsNumber--;
            var roomsIndexName = 1;
            //Placing all rooms
            while(_roomsNumber > 0 && _queueForRooms.Count > 0) {
                var actualRoom = _queueForRooms.Dequeue();
                var actualRoomConnectorComponent = actualRoom.GetComponentInChildren<ConnectorAvailability>();
                
                while (actualRoomConnectorComponent.ConnectorCount() > 0)
                {
                    if (_roomsNumber <= 0)
                    {
                        BlockAllDoors(actualRoomConnectorComponent);
                        break;
                    }

                    var indexOfFirstConnector = rng.Next(0, actualRoomConnectorComponent.ConnectorCount());
                    var connector = actualRoomConnectorComponent.GetConnector(indexOfFirstConnector);  //Picking one available connector from the list of connectors
                    actualRoomConnectorComponent.RemoveConnector(indexOfFirstConnector);
                    var oldConnectorTransform = connector.transform;
                    
                    var chosenPrefab = roomsPrefabs[GetRandomIndex(numberOfPrefabs, rng)];  //Picking position from another connector
                    var prefabConnectorComponent = chosenPrefab.GetComponentInChildren<ConnectorAvailability>(); 
                    var indexOfSecondConnector = rng.Next(0, prefabConnectorComponent.ConnectorCount());
                    var targetPrefabConnector = prefabConnectorComponent.GetConnector(indexOfSecondConnector);
                    var newConnectorTransform = targetPrefabConnector.transform;
                    
                    var newAngleRotation = oldConnectorTransform.eulerAngles.y + 180 - newConnectorTransform.localEulerAngles.y;
                    var newRoomRotation = Quaternion.Euler(0, newAngleRotation, 0); //Rotating room
                    var newRoomPosition = newConnectorTransform.position - chosenPrefab.transform.position;
                    var newRoomRotatedOffset = newRoomRotation * newRoomPosition;
                    var newRoomPositionOffset = oldConnectorTransform.position - newRoomRotatedOffset;  //Setting room position

                    if (AvailableSpace(chosenPrefab, newRoomPositionOffset,
                            newRoomRotation, groundLayerMask))
                    {
                        BlockDoor(oldConnectorTransform.position, oldConnectorTransform.rotation);
                        continue;
                    }
                    
                    var newRoom = Instantiate(chosenPrefab, newRoomPositionOffset, newRoomRotation); //
                    Physics.SyncTransforms();
                    
                    var newRoomComponent = newRoom.GetComponentInChildren<ConnectorAvailability>();              //// Arrangement position and rotation of new room//
                    newRoomComponent.RemoveConnector(indexOfSecondConnector);
                    
                    itemsSpawnerPoints.AddRange(LoadItemsSpawnerPoints(newRoom, valuableSpawnerTag));
                    
                    newRoom.name = "Room" + roomsIndexName;
                    roomsIndexName++;
                    
                    _queueForRooms.Enqueue(newRoom);
                    _roomsNumber--;
                }

                i++;
                if (i < _yieldTimer) continue;
                i = 0;
                yield return null;
            }

            foreach (var room in _queueForRooms)
            {
                var connectors = room.GetComponentInChildren<ConnectorAvailability>();
                BlockAllDoors(connectors);
            }
            _queueForRooms.Clear();
            yield return null;
        }

        private static GameObject PlaceFirstRoom(List<GameObject> roomsPrefabs)
        {
            const int roomNumber = 0;
            var room = roomsPrefabs[roomNumber];
            
            room = Instantiate(room, new Vector3(0,0,0), room.transform.rotation);
            Physics.SyncTransforms();
            room.name = "Room" + '0';
            
            return room;
        }

        private static int GetRandomIndex(int max, System.Random rng)
        {
            return rng.Next(0, max);
        }
        
        private static bool AvailableSpace(GameObject roomPrefab, Vector3 connectorPos, Quaternion connectorRot, LayerMask mask)
        {
            var colliders = roomPrefab.GetComponentsInChildren<BoxCollider>();
            
            foreach (var collider in colliders)
            {
                if((mask.value & (1 << collider.gameObject.layer)) == 0) continue;
                
                var centerInPrefab = collider.transform.TransformPoint(collider.center);
                var localCenterOffset = roomPrefab.transform.InverseTransformPoint(centerInPrefab);
                localCenterOffset = Vector3.Scale(localCenterOffset, roomPrefab.transform.localScale);
                var centerGlobal = connectorPos + connectorRot * localCenterOffset;

                var localRotation = Quaternion.Inverse(roomPrefab.transform.rotation) * collider.transform.rotation;
                var globalRotation = connectorRot * localRotation;
                
                var scaledSize = Vector3.Scale(collider.size, collider.transform.lossyScale);
                
                var halfExtents = (scaledSize / 2f) * 0.99f;
                
                if (Physics.CheckBox(centerGlobal, halfExtents, globalRotation, mask, QueryTriggerInteraction.Ignore))
                {
                    return true;
                }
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

        private static void BlockAllDoors(ConnectorAvailability connectors)
        {
            while (connectors.ConnectorCount() > 0)
            {
                var connector = connectors.GetConnector(0);
                BlockDoor(connector.transform.position, connector.transform.rotation);
                connectors.RemoveConnector(0);
            }
        }
        
        private static void BlockDoor(Vector3 position, Quaternion rotation)
        {
            Instantiate(_doorPrefab, position , rotation);
        }
    }
}
