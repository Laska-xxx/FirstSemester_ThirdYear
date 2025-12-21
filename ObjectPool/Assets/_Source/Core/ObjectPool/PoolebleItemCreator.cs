using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Core.ObjectPool
{
    public class PoolebleItemCreator<T> : IPoolebleItemCreator<T> where T : IPoolebleItem<T>
    {
        protected GameObject _itemPrefab;
        protected Transform _container;
        protected int _count;

        public PoolebleItemCreator(GameObject itemPrefab, Transform container, int count)
        {
            _itemPrefab = itemPrefab;
            _container = container;
            _count = count;
        }

        public Queue<T> CreateQueueItems()
        {
            var items = new Queue<T>();
            for (int i = 0; i < _count; i++)
            {
                var obj = Object.Instantiate(_itemPrefab, _container);
                if (obj.TryGetComponent<T>(out T item))
                {
                    item.End();
                    items.Enqueue(item);
                }
            }
            return items;
        }

        public T CreateItem()
        {
            var obj = Object.Instantiate(_itemPrefab, _container);
            return obj.GetComponent<T>();
        }
    }
}