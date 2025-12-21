using Core.ObjectPool;
using Enemy;
using System.Collections;
using UnityEngine;

namespace LivingObject
{
    public abstract class SpawnController : MonoBehaviour
    {
        [SerializeField] private float _xPos;
        [SerializeField] private float _minYPos;
        [SerializeField] private float _maxYPos;
        [SerializeField] private float _cooldown;

        protected IEnumerator SpawnCorutine()
        {
            while (true)
            {
                Spawn();
                yield return new WaitForSeconds(_cooldown);
            }
        }

        protected Vector3 SpawnPos()
        {
            float yPose = Random.Range(_minYPos, _maxYPos);
            return new Vector3(_xPos, yPose);
        }

        protected abstract void Spawn();

        private void OnDisable()
        {
            StopAllCoroutines();
        }
    }
}