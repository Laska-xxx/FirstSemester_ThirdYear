using LivingObject;
using Core.ObjectPool;

namespace Enemy
{
    public class EnemySpawnController : SpawnController
    {
        private IObjectPool<EnemyBase> _objectPool;

        public void Init(IObjectPool<EnemyBase> objectPool)
        {
            _objectPool = objectPool;
            StartCoroutine(SpawnCorutine());
        }
        protected override void Spawn()
        {
            var item = _objectPool.GetItem();
            item.Init(SpawnPos());
        }
    }
}