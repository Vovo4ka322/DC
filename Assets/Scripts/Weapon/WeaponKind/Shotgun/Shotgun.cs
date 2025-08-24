using UnityEngine;

public class Shotgun : BaseWeapon
{
    private ShotgunData _shotgunData;

    public Shotgun(ShotgunData data, Transform firePoint) : base(data, firePoint)
    {
        _shotgunData = data;
    }

    public override void Shoot()
    {
        if (!CanShoot()) return;

        for (int i = 0; i < _shotgunData.Pellets; i++)
        {
            float angle = Random.Range(-_shotgunData.SpreadAngle, _shotgunData.SpreadAngle);
            Quaternion rotation = FirePoint.rotation * Quaternion.Euler(0, angle, 0);
            SpawnBullet(FirePoint.position, rotation);
        }

        float lastShotTime = Time.time;
        ChangeLastShotTime(lastShotTime);
    }
}