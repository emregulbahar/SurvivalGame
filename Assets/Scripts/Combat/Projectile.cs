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

        [Tooltip("Sprite çizimi sağa bakmıyorsa (örn. yukarı bakan bir mermi) burayı düzelt: sağa bakan=0, yukarı bakan=-90, aşağı bakan=90")]
        [SerializeField] private float spriteAngleOffset = 0f;

        // Merminin çarpmaması gereken layer'lar (örn. mermiyi ateşleyen oyuncu/düşman kendi layer'ı).
        [SerializeField] private LayerMask ignoreLayers;

        private Rigidbody2D rb;
        private Vector2 aimDirection;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;

            // Weapon.cs'in ayarladığı gerçek hedef yönü offset'ten etkilenmeden saklanır.
            aimDirection = transform.right;

            if (spriteAngleOffset != 0f)
                transform.Rotate(0f, 0f, spriteAngleOffset); // sadece görsel düzeltme
        }

        private void Start()
        {
            rb.linearVelocity = aimDirection * speed;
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
