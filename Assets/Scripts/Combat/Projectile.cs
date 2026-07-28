using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>
    /// Basit bir mermi: düz çizgide ilerler, IDamageable ile karşılaşınca hasar verir,
    /// ömrü dolunca (lifeTime) kendini yok eder. Weapon.cs bunu hedefe doğru spawnlar.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))] // Inspector'da "Is Trigger" işaretli olmalı
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 12f;
        [SerializeField] private int damage = 10;
        [SerializeField] private float lifeTime = 3f;

        // Merminin çarpmaması gereken layer'lar (örn. mermiyi ateşleyen oyuncu/düşman kendi layer'ı).
        [SerializeField] private LayerMask ignoreLayers;

        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
        }

        private void Start()
        {
            rb.linearVelocity = transform.right * speed;
            Destroy(gameObject, lifeTime);
        }

        /// <summary>Sahibi (Weapon/Enemy) tarafından spawn edildikten hemen sonra ayarlanır.</summary>
        public void Configure(int newDamage, float newSpeed, LayerMask newIgnoreLayers)
        {
            damage = newDamage;
            speed = newSpeed;
            ignoreLayers = newIgnoreLayers;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (((1 << other.gameObject.layer) & ignoreLayers) != 0)
                return;

            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
