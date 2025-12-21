using Core.ObjectPool;
using LivingObject;
using System;
using UnityEngine;

namespace Bullet
{
    public class BulletBase : LivingObjectMove, IPoolebleItem<BulletBase>
    {
        public event Action<BulletBase> OnObjectLifeEndRequest;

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