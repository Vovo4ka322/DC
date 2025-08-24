using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private EnemyData _data;

    private EnemyMovement _movement;
    private Transform _target;
    private Coroutine _coroutine;
    private ObjectPool<Enemy> _pool;

    public Health Health => _health;

    private void OnEnable()
    {
        _health.Death += Die;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Player player))
            player.Health.Lose(_data.Damage);
    }

    private void OnDisable()
    {
        _health.Death -= Die;
    }

    public void Init(Transform target, ObjectPool<Enemy> pool)
    {
        _target = target;
        _pool = pool;
        _movement = new();
        _health.SetMaxValue(_data.Health);
        _coroutine = StartCoroutine(Move());
    }

    private void Die()
    {
        _pool.ReturnToPool(this);
    }

    private IEnumerator Move()
    {
        bool isWorking = true;
        
        while (isWorking)
        {
            _movement.Move(transform, _target, _data.MovementSpeed);

            yield return null;
        }
    }
}