using TMPro;
using UnityEngine;

public class PlayerDataViewer : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private TextMeshProUGUI _text;

    private void Start()
    {
        _text.text = "Health: " + _player.Health.CurrentValue;
    }

    private void OnEnable()
    {
        _player.Health.Changed += ChangeValue;
    }

    private void OnDisable()
    {
        _player.Health.Changed -= ChangeValue;
    }
    
    private void ChangeValue(float value)
    {
        _text.text = "Health: " + value;
    }
}
