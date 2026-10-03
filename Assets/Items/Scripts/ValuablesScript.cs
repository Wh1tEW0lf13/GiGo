using Items.Scripts;
using UnityEngine;

namespace Valuables.Scripts
{
    public class ValuablesScript : MonoBehaviour
    {
        public ValuablesData valuablesData;
        public int hp = 100;

        void Start()
        {
            valuablesData.ItemName = gameObject.name;
        }

    }
}
