using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>Damages the player while touching it. The player's Health invulnerability limits the rate.</summary>
    public class ContactDamage : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private EnemyData _data;

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag(PlayerTag)) return;
            if (collision.collider.TryGetComponent(out IDamageable target)) target.TakeDamage(_data.ContactDamage);
        }
    }
}
