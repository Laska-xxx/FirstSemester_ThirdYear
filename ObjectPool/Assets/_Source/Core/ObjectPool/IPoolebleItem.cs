using System;
using UnityEngine;

namespace Core.ObjectPool
{
    public interface IPoolebleItem <out T>
    {
        void Init(Vector3 position);
        void End();
        public event Action<T> OnObjectLifeEndRequest;
    }
}