using LivingObject;
using Core.ObjectPool;

namespace Obstacle
{
    public class ObstacleSpawnController : SpawnController
    {
        private IObjectPool<ObstacleBase> _objectPool;

        public void Init(IObjectPool<ObstacleBase> objectPool)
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