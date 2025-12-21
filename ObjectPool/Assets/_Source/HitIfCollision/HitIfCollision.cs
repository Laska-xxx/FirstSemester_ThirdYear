using Bullet;
using Core.ObjectPool;
using Creature;
using Enemy;
using LivingObject;
using Obstacle;
using UnityEngine;

namespace HitIfCollision
{
    public class HitIfCollision : MonoBehaviour 
    {
        private IPoolebleItem<Component> _baseComponent;
        private int _damage;

        private void Start()
        {
            if (TryGetComponent<EnemyBase>(out var component))
                _baseComponent = component;
            if (TryGetComponent<BulletBase>(out var component1))
                _baseComponent = component1;
            if (TryGetComponent<ObstacleBase>(out var component2))
                _baseComponent = component2;
            if (gameObject.TryGetComponent<CreatureMove>(out var creature))
            {
                _damage = creature.CreatureData.Damage;
                return;
            }

            if (gameObject.TryGetComponent<LivingObjectMove>(out var livingObject))
            {
                _damage = livingObject.LivingObjectData.Damage;
                return;
            }
        }


        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent<IDamageble>(out var prey))
            {
                prey.GetDamage(_damage);
                print(_baseComponent);
            }
            else
            {
                
                _baseComponent?.End();
            }
        }
    }
}