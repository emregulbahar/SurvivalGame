using UnityEngine;
using SurvivalGame.Combat;
using SurvivalGame.Pickups;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Basit takip eden düşman: oyuncuya doğru hareket eder, temas edince periyodik hasar verir,
    /// mermi/hasar alınca can kaybeder, canı bitince ölüm animasyonunu oynatıp yok olur.
    /// Sahnede Rigidbody2D + Collider2D (Is Trigger KAPALI) + "Enemy" layer ile kullanılmalı.
    ///
    /// Animasyon kurulumu için: Tools > Survival Game > Setup Enemy Animations menüsünü çalıştır
    /// (Assets/Editor/EnemyAnimationSetup.cs) — her varyant (1-6) için Animator Controller otomatik kurulur.
    /// Animator'ın Controller alanına ilgili Enemy{N}Controller.controller'ı sürükle.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    public class Enemy : MonoBehaviour, IDamageable
    {
        [SerializeField] private EnemyData data;
        [SerializeField] private float deathAnimDuration = 1f;

        private static readonly int FacingUpHash = Animator.StringToHash("FacingUp");
        private static readonly int DeadHash = Animator.StringToHash("Dead");

        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private Collider2D col;
        private EnemyHealthBar healthBar;
        private Transform player;
        private int currentHealth;
        private int effectiveMaxHealth;
        private int effectiveContactDamage;
        private int effectiveXpReward;
        private float nextContactDamageTime;
        private bool isDead;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            col = GetComponent<Collider2D>();
            healthBar = GetComponentInChildren<EnemyHealthBar>(true);
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            if (data != null)
            {
                currentHealth = data.maxHealth;
                effectiveMaxHealth = data.maxHealth;
                effectiveContactDamage = data.contactDamage;
                effectiveXpReward = data.xpReward;
                if (data.sprite != null)
                    spriteRenderer.sprite = data.sprite;
            }

            // Sprite atanmadan Collider2D eklenirse Unity boyutu neredeyse sıfıra ayarlar; düzelt.
            if (col is BoxCollider2D box && box.size.sqrMagnitude < 0.01f)
                box.size = spriteRenderer.sprite != null ? spriteRenderer.sprite.bounds.size : Vector2.one;

            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        private void FixedUpdate()
        {
            if (isDead || player == null || data == null)
                return;

            Vector2 direction = ((Vector2)player.position - rb.position).normalized;
            rb.linearVelocity = direction * data.moveSpeed;
            spriteRenderer.flipX = direction.x < 0f;
            animator.SetBool(FacingUpHash, direction.y > 0f);
        }

        /// <summary>EnemySpawner tarafından spawn edildikten hemen sonra çağrılır (WaveManager'a göre).</summary>
        public void ApplyDifficultyMultiplier(float multiplier)
        {
            if (data == null)
                return;

            currentHealth = Mathf.RoundToInt(data.maxHealth * multiplier);
            effectiveMaxHealth = currentHealth;
            effectiveContactDamage = Mathf.RoundToInt(data.contactDamage * multiplier);
            effectiveXpReward = Mathf.RoundToInt(data.xpReward * multiplier);
        }

        public void TakeDamage(int amount)
        {
            if (isDead)
                return;

            currentHealth -= amount;
            healthBar?.SetHealth(effectiveMaxHealth > 0 ? (float)currentHealth / effectiveMaxHealth : 0f);

            if (currentHealth <= 0)
                Die();
        }

        private void Die()
        {
            isDead = true;
            rb.linearVelocity = Vector2.zero;
            col.enabled = false;
            animator.SetTrigger(DeadHash);
            healthBar?.Hide();

            if (data != null && data.xpPickupPrefab != null)
            {
                XpPickup pickup = Instantiate(data.xpPickupPrefab, transform.position, Quaternion.identity);
                pickup.Configure(effectiveXpReward);
            }

            Destroy(gameObject, deathAnimDuration);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (isDead || data == null || Time.time < nextContactDamageTime)
                return;

            if (collision.collider.CompareTag("Player") && collision.collider.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(effectiveContactDamage);
                nextContactDamageTime = Time.time + data.damageInterval;
            }
        }
    }
}
