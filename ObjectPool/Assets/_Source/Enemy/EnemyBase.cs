using Core.ObjectPool;
using System;
using UnityEngine;

namespace Enemy
{
    public class EnemyBase : MonoBehaviour ,IPoolebleItem<EnemyBase>
    {
        private EnemyMovement _enemyMovement;
        public event Action<EnemyBase> OnObjectLifeEndRequest;

        public void Init(Vector3 pos)
        {
            gameObject.transform.position = pos;
            gameObject.SetActive(true);
            
            if (_enemyMovement == null)
            {
                TryGetComponent<EnemyMovement>(out _enemyMovement);
            }
               
            _enemyMovement.Move();

        }

        public void End()
        {
            OnObjectLifeEndRequest?.Invoke(this);
            gameObject.SetActive(false);
        }
    }

}