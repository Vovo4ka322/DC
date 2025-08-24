using UnityEngine;

public class AutoRifle : BaseWeapon
{
    public AutoRifle(AutoRifleData data, Transform firePoint) : base(data, firePoint) { }

    public override void Shoot()
    {
        if (!CanShoot()) 
            return;

        SpawnBullet(FirePoint.position, FirePoint.rotation);
        float lastShotTime = Time.time;
        ChangeLastShotTime(lastShotTime);
    }
}