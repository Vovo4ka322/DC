using System;
using UnityEngine;

[Serializable]
public class Health
{
    private float _currentValue;
    private float _maxValue;

    public event Action<float> Changed;
    public event Action Death;

    public float CurrentValue => _currentValue;
    
    public bool IsDead => _currentValue <= 0;

    public void SetMaxValue(float maxValue)
    {
        _maxValue = maxValue;
        _currentValue = _maxValue;
    }

    public void Lose(float damage)
    {
        if (IsDead)
            return;

        _currentValue = Mathf.Clamp(_currentValue - damage, 0, _maxValue);

        Changed?.Invoke(_currentValue);

        if (IsDead)
            Death?.Invoke();
    }
}