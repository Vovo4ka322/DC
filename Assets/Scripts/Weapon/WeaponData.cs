using UnityEngine;

public abstract class WeaponData : ScriptableObject
{
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _bulletSpeed = 20f;
    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _fireRate = 0.2f;
    
    public Bullet BulletPrefab => _bulletPrefab;
    public float BulletSpeed => _bulletSpeed;
    public float Damage => _damage;
    public float FireRate => _fireRate;
}