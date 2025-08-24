using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private AutoRifleData _autoRifleData;
    [SerializeField] private ShotgunData _shotgunData;
    [SerializeField] private Transform _firePoint;

    private IWeapon _currentWeapon;
    private IWeapon _autoRifle;
    private IWeapon _shotgun;

    private void Awake()
    {
        _autoRifle = new AutoRifle(_autoRifleData, _firePoint);
        _shotgun = new Shotgun(_shotgunData, _firePoint);
        _currentWeapon = _autoRifle;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            _currentWeapon = _autoRifle;

        if (Input.GetKeyDown(KeyCode.Alpha2))
            _currentWeapon = _shotgun;

        if (Input.GetMouseButton(0))
            _currentWeapon.Shoot();
    }
}