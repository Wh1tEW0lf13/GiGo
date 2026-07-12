using System;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace Entities.NPC.Scripts
{
    public class EnemyAttack : MonoBehaviour
    {
        private NavMeshAgent _nmAgent;
        private GameObject _player;

        [SerializeField]
        private int damage;
        [SerializeField] 
        private int damageDistance;
        void Start()
        {
            _nmAgent = GetComponent<NavMeshAgent>();
            _player = GameObject.FindGameObjectsWithTag("Player").First();
        }

        void Update()
        {
            var enemyDistance = Vector3.Distance(_player.transform.position, transform.position);
            if (damageDistance > enemyDistance)
            {
                _nmAgent.stoppingDistance = damageDistance;
                Debug.Log("Przytulam Cię za: " + damageDistance);
            }
            else
            {
                _nmAgent.destination = _player.transform.position;
            }
        }
    }
}
