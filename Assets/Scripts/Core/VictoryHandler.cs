using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>Freezes the game and shows the victory screen when the run timer reaches zero.</summary>
    public class VictoryHandler : MonoBehaviour
    {
        [SerializeField] private RunTimer _timer;
        [SerializeField] private GameObject _victoryScreen;

        private void Awake() => _victoryScreen.SetActive(false);

        private void OnEnable() => _timer.Finished += OnFinished;
        private void OnDisable() => _timer.Finished -= OnFinished;

        private void OnFinished()
        {
            Time.timeScale = 0f;
            _victoryScreen.SetActive(true);
        }
    }
}
