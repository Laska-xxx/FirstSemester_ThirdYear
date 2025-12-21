using Core.ObjectPool;
using System;
using UnityEngine;

namespace Enemy
{
    public class EnemyBase : MonoBehaviour ,IPoolebleItem<EnemyBase>
    {
        public event Action<EnemyBase> OnObjectLifeEndRequest;

        public void Init(Vector3 pos)
        {
            gameObject.transform.position = pos;
            gameObject.SetActive(true);
        }

        public void End()
        {
            OnObjectLifeEndRequest?.Invoke(this);
            gameObject.SetActive(false);
        }
    }

}