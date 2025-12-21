using Bullet;
using Core.ObjectPool;
using UnityEngine;

namespace Player
{
    public class PlayerShoot : MonoBehaviour
    {
        private IObjectPool<BulletBase> _bulletPool;
        public void Init(IObjectPool<BulletBase> objectPool)
        {
            _bulletPool = objectPool;
        }
        public void Shoot()
        {
            var bullet = _bulletPool.GetItem();
            bullet.Init(gameObject.transform.position);
        }
    }
}