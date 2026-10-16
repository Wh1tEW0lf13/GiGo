using UnityEngine;
using UnityEngine.UIElements;

namespace UI.Scripts
{
    public class VitalityBarScript : MonoBehaviour
    {
        public static VitalityBarScript Instance { get; private set; }
        private UIDocument _uiDocument;
        private VisualElement _vitalityBar;
        private ProgressBar _hp;
        private ProgressBar _water;
        private ProgressBar _food;
        private ProgressBar _sprint;
        
        private void Start()
        {
            Instance = this;
            _uiDocument = GetComponent<UIDocument>();
            _vitalityBar = _uiDocument.rootVisualElement.Q("VitalityBar");
            _hp = _vitalityBar.Q<ProgressBar>("Health");
            _water = _vitalityBar.Q<ProgressBar>("Water");
            _food = _vitalityBar.Q<ProgressBar>("Food");
            _sprint = _vitalityBar.Q<ProgressBar>("Sprint");
        }
        
        public void ChangeHealth(float value)
        {
            _hp.value = value;
        }

        public void ChangeWater(float value)
        {
            _water.value = value;
        }

        public void ChangeFood(float value)
        {
            _food.value = value;
        }

        public void ChangeSprint(float value)
        {
            _sprint.value = value;
        }
    }
}
