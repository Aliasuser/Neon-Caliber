using NeonCaliber.Combat;
using NeonCaliber.Player;
using NeonCaliber.Upgrades;
using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>Maps game events to sound effects. Gameplay code never plays audio directly.</summary>
    public class GameAudio : MonoBehaviour
    {
        [SerializeField] private SfxPlayer _sfx;

        [Header("Event Sources")]
        [SerializeField] private Health _playerHealth;
        [SerializeField] private PlayerExperience _experience;
        [SerializeField] private RunTimer _timer;
        [SerializeField] private UpgradeManager _upgrades;

        [Header("Combat")]
        [SerializeField] private SoundEffect _playerShot;
        [Tooltip("Optional. Lets the equipped weapon override the shot sound.")]
        [SerializeField] private NeonCaliber.Combat.WeaponController _weapon;
        [SerializeField] private SoundEffect _enemyShot;
        [SerializeField] private SoundEffect _enemyHit;
        [SerializeField] private SoundEffect _enemyDeath;
        [SerializeField] private SoundEffect _explosion;
        [SerializeField] private SoundEffect _playerHurt;
        [SerializeField] private SoundEffect _reloadStart;
        [SerializeField] private SoundEffect _reloadEnd;

        [Header("Progress")]
        [SerializeField] private SoundEffect _xpPickup;
        [SerializeField] private SoundEffect _levelUp;
        [SerializeField] private SoundEffect _upgradePicked;
        [SerializeField] private SoundEffect _runDeath;
        [SerializeField] private SoundEffect _runVictory;

        private void OnEnable()
        {
            CombatEvents.ShotFired += OnShotFired;
            CombatEvents.EnemyProjectileFired += OnEnemyShot;
            CombatEvents.PlayerProjectileHit += OnEnemyHit;
            CombatEvents.EnemyKilled += OnEnemyKilled;
            CombatEvents.Explosion += OnExplosion;
            CombatEvents.ReloadStarted += OnReloadStarted;
            CombatEvents.ReloadFinished += OnReloadFinished;
            _playerHealth.Damaged += OnPlayerDamaged;
            _playerHealth.Died += OnPlayerDied;
            _experience.Changed += OnXpChanged;
            _experience.LeveledUp += OnLeveledUp;
            _timer.Finished += OnVictory;
            _upgrades.UpgradeChosen += OnUpgradeChosen;
        }

        private void OnDisable()
        {
            CombatEvents.ShotFired -= OnShotFired;
            CombatEvents.EnemyProjectileFired -= OnEnemyShot;
            CombatEvents.PlayerProjectileHit -= OnEnemyHit;
            CombatEvents.EnemyKilled -= OnEnemyKilled;
            CombatEvents.Explosion -= OnExplosion;
            CombatEvents.ReloadStarted -= OnReloadStarted;
            CombatEvents.ReloadFinished -= OnReloadFinished;
            _playerHealth.Damaged -= OnPlayerDamaged;
            _playerHealth.Died -= OnPlayerDied;
            _experience.Changed -= OnXpChanged;
            _experience.LeveledUp -= OnLeveledUp;
            _timer.Finished -= OnVictory;
            _upgrades.UpgradeChosen -= OnUpgradeChosen;
        }

        private void OnShotFired(Vector2 origin, Vector2 direction)
        {
            SoundEffect sound = _weapon != null && _weapon.Current != null && _weapon.Current.FireSound != null
                ? _weapon.Current.FireSound
                : _playerShot;
            _sfx.Play(sound);
        }
        private void OnEnemyShot(Vector2 origin) => _sfx.Play(_enemyShot);
        private void OnEnemyHit(ProjectileHit hit) => _sfx.Play(_enemyHit);
        private void OnEnemyKilled(Vector2 position, int xp) => _sfx.Play(_enemyDeath);
        private void OnExplosion(Vector2 center, float radius) => _sfx.Play(_explosion);
        private void OnReloadStarted(float duration) => _sfx.Play(_reloadStart);
        private void OnReloadFinished() => _sfx.Play(_reloadEnd);
        private void OnPlayerDamaged(float amount, float remaining) { if (remaining > 0f) _sfx.Play(_playerHurt); }
        private void OnPlayerDied() => _sfx.Play(_runDeath);
        private void OnXpChanged(int xp, int needed, int level) => _sfx.Play(_xpPickup);
        private void OnLeveledUp(int level) => _sfx.Play(_levelUp);
        private void OnUpgradeChosen(UpgradeData upgrade) => _sfx.Play(_upgradePicked);
        private void OnVictory() => _sfx.Play(_runVictory);
    }
}
