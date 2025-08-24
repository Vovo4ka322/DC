using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/ShotgunData")]
public class ShotgunData : WeaponData
{
    [SerializeField] private int _pellets = 5;
    [SerializeField] private float _spreadAngle = 15f;
    
    public int Pellets => _pellets;
    public float SpreadAngle => _spreadAngle;
}