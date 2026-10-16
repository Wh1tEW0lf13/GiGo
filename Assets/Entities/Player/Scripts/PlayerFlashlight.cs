using System;
using UnityEngine;

namespace Entities.Player.Scripts
{
    public class PlayerFlashlight : MonoBehaviour
    {
        private Light _light;
        private void Awake()
        {
            _light = gameObject.GetComponent<Light>();
        }
        
        public void EnableOrDisableLight()
        {
            _light.enabled = !_light.enabled;
        }
    }
}
