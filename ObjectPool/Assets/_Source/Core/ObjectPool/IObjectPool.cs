namespace Core.ObjectPool
{
    public interface IObjectPool<T> where T : IPoolebleItem<T>
    {
        T GetItem();
        void PutToPool(T item);
        public delegate T ItemCreateAction();
    }
}