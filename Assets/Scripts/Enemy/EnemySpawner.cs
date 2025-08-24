using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner
{
    private readonly List<ObjectPool<Enemy>> _enemyPools = new();
    private readonly CameraBounds _cameraBounds;
    private readonly float _spawnMargin;
    private readonly float _spawnInterval;
    private readonly Transform _target;

    public EnemySpawner(CameraBounds cameraBounds, Transform target, float spawnMargin, float spawnInterval, List<Enemy> enemies, int poolSize = 10)
    {
        _cameraBounds = cameraBounds;
        _target = target;
        _spawnInterval = spawnInterval;
        _spawnMargin = spawnMargin;

        foreach (var prefab in enemies)
        {
            ObjectPool<Enemy> pool = new ObjectPool<Enemy>(prefab, poolSize, null);
            
            _enemyPools.Add(pool);
        }
    }

    public IEnumerator StartSpawn()
    {
        while (true)
        {
            Spawn();
            
            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    private void Spawn()
    {
        ObjectPool<Enemy> pool = _enemyPools[Random.Range(0, _enemyPools.Count)];
        Enemy enemy = pool.Get();

        enemy.transform.position = _cameraBounds.GetRandomPointOutside(_spawnMargin);
        enemy.transform.SetParent(null);
        enemy.Init(_target, pool);
    }
}