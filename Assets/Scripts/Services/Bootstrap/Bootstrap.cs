using System.Collections.Generic;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private Camera _camera;
    [SerializeField] private float _spawnMargin;
    [SerializeField] private float _spawnInterval;
    [SerializeField] private List<Enemy> _enemies;

    private EnemySpawner _spawner;
    private CameraBounds _cameraBounds;

    private void Awake()
    {
        _cameraBounds = new(_camera);
        _spawner = new(_cameraBounds, _target, _spawnMargin, _spawnInterval, _enemies);
        
        StartCoroutine(_spawner.StartSpawn());
    }
}