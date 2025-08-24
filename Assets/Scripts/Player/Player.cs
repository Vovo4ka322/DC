using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _health = 100f;
    
    [field: SerializeField] public Health Health { get; private set; }

    private void Awake() => Health.SetMaxValue(_health);

    private void OnEnable() => Health.Death += Die;

    private void OnDisable() => Health.Death -= Die;

    public void Die() => Destroy(gameObject);
}
