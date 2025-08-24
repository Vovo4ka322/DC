using UnityEngine;

public abstract class BaseWeapon : IWeapon
{
    private int _poolSize = 15;
    private float _maxDistance = 30f;
    private float LastShotTime;
    private ObjectPool<Bullet> _bulletPool;
    private WeaponData _data;
    
    public Transform FirePoint {get; private set;}
    
    public BaseWeapon(WeaponData data, Transform firePoint)
    {
        _data = data;
        FirePoint = firePoint;

        Bullet bulletPrefab = _data.BulletPrefab;
        _bulletPool = new ObjectPool<Bullet>(bulletPrefab, _poolSize, null);
    }

    public abstract void Shoot();

    public float ChangeLastShotTime(float currentTime) => LastShotTime = currentTime;
    
    protected void SpawnBullet(Vector3 position, Quaternion rotation)
    {
        var bullet = _bulletPool.Get();
        bullet.transform.position = position;

        Vector3 direction = rotation * Vector3.forward;

        bullet.Initialize(
            direction,
            _data.BulletSpeed,
            _data.Damage,
            _maxDistance,
            _bulletPool
        );
    }

    protected bool CanShoot() => Time.time >= LastShotTime + _data.FireRate;
}