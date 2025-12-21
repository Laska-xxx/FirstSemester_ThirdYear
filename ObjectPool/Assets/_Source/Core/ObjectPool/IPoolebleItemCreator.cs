using System.Collections.Generic;

namespace Core.ObjectPool
{
    public interface IPoolebleItemCreator<T> where T : IPoolebleItem<T>
    {
        Queue<T> CreateQueueItems();
        IObjectPool<T>.ItemCreateAction GetCreateAction()
        {
            return CreateItem;
        }
        T CreateItem();
    }
}