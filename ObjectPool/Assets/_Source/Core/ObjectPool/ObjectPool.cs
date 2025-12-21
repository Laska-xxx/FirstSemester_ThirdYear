using System;
using System.Collections.Generic;
using Object = UnityEngine.Object;
namespace Core.ObjectPool
{
    public class ObjectPool<T> : IObjectPool<T> where T : IPoolebleItem<T>
    {
        protected readonly Queue<T> _items = new();
        protected readonly List<T> _usedItems = new();
        protected IObjectPool<T>.ItemCreateAction _itemCreateAction;
        public ObjectPool(Queue<T> items, IObjectPool<T>.ItemCreateAction itemCreateAction)
        {
            _items = items;
            _itemCreateAction = itemCreateAction;
        }

        public T GetItem()
        {
            if (_items.Count == 0)
            {
                PutToPool(_itemCreateAction());
            }

            var item = _items.Dequeue();
            _usedItems.Add(item);

            item.OnObjectLifeEndRequest += PutToPool;
            return item;
        }

        public void PutToPool(T item)
        {
            if (_items.Contains(item))
                return;
            if (_usedItems.Contains(item))
                _usedItems.Remove(item);
            _items.Enqueue(item);
        }
    }
}
