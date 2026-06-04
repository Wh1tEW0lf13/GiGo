using UnityEngine;

namespace Valuables
{
    public class ValuablesScript : MonoBehaviour
    {
        public ValuablesData valuablesData;

        void Start()
        {
            valuablesData.ItemName = gameObject.name;
        }
    }
}
