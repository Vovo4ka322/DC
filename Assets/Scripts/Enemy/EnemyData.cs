using UnityEngine;

[CreateAssetMenu(menuName = "Enemies/EnemyData")]
public class EnemyData : ScriptableObject
{
    [field:SerializeField] public float Health { get; private set; }
    
    [field:SerializeField] public float Damage { get; private set; }
    
    [field:SerializeField] public float MovementSpeed { get; private set; }
}
