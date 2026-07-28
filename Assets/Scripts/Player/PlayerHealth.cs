using System;
using System.Collections;
using UnityEngine;
using SurvivalGame.Combat;

namespace SurvivalGame.Player
{
    /// <summary>
    /// Oyuncunun can/ölüm mantığı. PlayerController'dan ayrı tutuldu ki
    /// düşmanlar da bağımsız olarak Health komponenti kullanabilsin.
    /// </summary>
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [Header("Health")]
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private float invincibilityDuration = 0.5f;

        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        /// <summary>UI'ın can barını güncellemesi için: (mevcut, maksimum)</summary>
        public event Action<int, int> OnHealthChanged;
        public event Action OnDied;

        private bool isInvincible;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (IsDead || isInvincible || amount <= 0)
                return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth == 0)
            {
                Die();
                return;
            }

            if (invincibilityDuration > 0f)
                StartCoroutine(InvincibilityRoutine());
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0)
                return;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        private void Die()
        {
            IsDead = true;
            OnDied?.Invoke();
        }

        private IEnumerator InvincibilityRoutine()
        {
            isInvincible = true;
            yield return new WaitForSeconds(invincibilityDuration);
            isInvincible = false;
        }
    }
}
