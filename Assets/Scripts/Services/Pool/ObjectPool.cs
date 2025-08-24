using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component
{
    private readonly Queue<T> _objects = new ();
    private readonly T _prefab;
    private readonly Transform _parent;

    public ObjectPool(T prefab, int initialSize, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;

        for (int i = 0; i < initialSize; i++)
        {
            T @object = Object.Instantiate(_prefab, _parent);
            @object.gameObject.SetActive(false);
            _objects.Enqueue(@object);
        }
    }

    public T Get()
    {
        if (_objects.Count == 0)
        {
            T @object = Object.Instantiate(_prefab, _parent);
            @object.gameObject.SetActive(false);
            _objects.Enqueue(@object);
        }

        var pooledObject = _objects.Dequeue();
        pooledObject.gameObject.SetActive(true);
        
        return pooledObject;
    }

    public void ReturnToPool(T @object)
    {
        @object.gameObject.SetActive(false);
        _objects.Enqueue(@object);
    }
}