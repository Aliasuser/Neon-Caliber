using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>Freezes the game and shows the game-over screen when the player dies.</summary>
    public class GameOverHandler : MonoBehaviour
    {
        [SerializeField] private Health _playerHealth;
        [SerializeField] private GameObject _gameOverScreen;

        private void Awake()
        {
            Time.timeScale = 1f;
            _gameOverScreen.SetActive(false);
        }

        private void OnEnable() => _playerHealth.Died += OnPlayerDied;
        private void OnDisable() => _playerHealth.Died -= OnPlayerDied;

        private void OnPlayerDied()
        {
            Time.timeScale = 0f;
            _gameOverScreen.SetActive(true);
        }
    }
}
