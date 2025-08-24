using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Restart : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private Button _buttonRestart;
    [SerializeField] private Image _imageRestart;

    private void OnEnable()
    {
        _player.Health.Death += TurnOnDeadScreen;
        _buttonRestart.onClick.AddListener(RestartScene);
    }

    private void OnDisable()
    {
        _player.Health.Death -= TurnOnDeadScreen;
        _buttonRestart.onClick.RemoveListener(RestartScene);
    }
    
    private void TurnOnDeadScreen()
    {
        _imageRestart.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }
    
    private void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}