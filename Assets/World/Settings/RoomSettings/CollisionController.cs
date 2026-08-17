using System;
using UnityEngine;

namespace World.Settings.RoomSettings
{
    public class CollisionController : MonoBehaviour
    {
        public bool isCollided =  false;

        private void OnTriggerEnter(Collider other)
        {
            isCollided = true;
            Debug.Log(other.gameObject.name);
        }

        private void OnTriggerExit(Collider other)
        {
            isCollided = false;
            Debug.Log(other.gameObject.name);
        }

        public void DisableTrigger()
        {
            foreach (var trigger in transform.GetComponents<BoxCollider>())
            {
                trigger.isTrigger = false;
            }
        }
    }
}
