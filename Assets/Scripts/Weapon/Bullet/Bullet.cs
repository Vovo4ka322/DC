using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector3 _direction;
    private float _speed;
    private float _damage;
    private float _maxDistance;
    private ObjectPool<Bullet> _pool;
    private Coroutine _flyRoutine;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Enemy enemy))
            enemy.Health.Lose(_damage);

        ReturnToPool();
    }

    public void Initialize(Vector3 direction, float speed, float damage, float maxDistance, ObjectPool<Bullet> pool)
    {
        _direction = direction.normalized;
        _speed = speed;
        _damage = damage;
        _maxDistance = maxDistance;
        _pool = pool;

        transform.forward = _direction;

        if (_flyRoutine != null)
            StopCoroutine(_flyRoutine);

        _flyRoutine = StartCoroutine(Fly());
    }

    private IEnumerator Fly()
    {
        float distanceTravelled = 0f;

        while (distanceTravelled < _maxDistance)
        {
            float step = _speed * Time.deltaTime;
            transform.position += _direction * step;
            distanceTravelled += step;

            yield return null;
        }

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (_flyRoutine != null)
        {
            StopCoroutine(_flyRoutine);
            _flyRoutine = null;
        }

        _pool.ReturnToPool(this);
    }
}