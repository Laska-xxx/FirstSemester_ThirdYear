using UnityEngine;
using LivingObject;
using Core.ObjectPool;
using System;

namespace Obstacle
{
    public class ObstacleBase : LivingObjectMove, IPoolebleItem<ObstacleBase>
    {
        public event Action<ObstacleBase> OnObjectLifeEndRequest;

        public void Init(Vector3 pos)
        {
            gameObject.SetActive(true);
            gameObject.transform.position = pos;
        }

        public void End()
        {
            OnObjectLifeEndRequest?.Invoke(this);
            gameObject.SetActive(false);
        }
    }
}