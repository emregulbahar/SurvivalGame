using UnityEngine;

namespace SurvivalGame.Combat
{
    /// <summary>
    /// Tek bir silah slotunun çalışma zamanı davranışı (Brotato tarzı otomatik ateş):
    /// karakterin etrafında sabit bir noktada durur, menzildeki en yakın düşmana göre
    /// WeaponData.rotationFrames içinden doğru açı karesini seçer (pixel-art'ta gerçek
    /// Transform döndürmek yerine hazır kare kullanmak daha temiz görünür),
    /// cooldown dolunca hedefe mermi ateşler.
    /// Elle sahneye eklenmez — WeaponManager.AddWeapon() tarafından spawn edilip Initialize edilir.
    /// </summary>
    public class Weapon : MonoBehaviour
    {
        public WeaponData Data => data;

        private WeaponData data;
        private LayerMask enemyLayer;
        private LayerMask bulletIgnoreLayers;
        private SpriteRenderer visual;
        private float nextFireTime;

        public void Initialize(WeaponData weaponData, LayerMask enemies, LayerMask ignoreLayers, float slotAngle, float radius)
        {
            data = weaponData;
            enemyLayer = enemies;
            bulletIgnoreLayers = ignoreLayers;

            SetSlot(slotAngle, radius);

            visual = gameObject.AddComponent<SpriteRenderer>();
            visual.sortingOrder = 5; // karakterin üstünde görünsün

            if (data.rotationFrames != null && data.rotationFrames.Length > 0)
                visual.sprite = data.rotationFrames[data.rotationFrames.Length / 2]; // varsayılan: yatay (sağa bakan) kare

            if (data.projectilePrefab == null)
                Debug.LogWarning($"Weapon '{data.weaponName}': Projectile Prefab atanmamış, ateş edemeyecek.", this);
            if (enemyLayer.value == 0)
                Debug.LogWarning($"Weapon '{data.weaponName}': Enemy Layer 'Nothing', düşman bulunamayacak.", this);
            if (data.rotationFrames == null || data.rotationFrames.Length == 0)
                Debug.LogWarning($"Weapon '{data.weaponName}': Rotation Frames boş, silah dönmeyecek.", this);

            Debug.Log($"Weapon '{data.weaponName}' oluşturuldu. Range={data.range}, EnemyLayer={enemyLayer.value}", this);
        }

        /// <summary>WeaponManager, silah sayısı değiştikçe tüm silahları yeniden dengeli dağıtmak için çağırır.</summary>
        public void SetSlot(float slotAngle, float radius)
        {
            transform.localPosition = Quaternion.Euler(0f, 0f, slotAngle) * Vector3.up * radius;
        }

        private void Update()
        {
            if (data == null)
                return;

            Transform target = FindNearestEnemy();
            if (target != null)
                FaceTarget(target);

            if (target == null || Time.time < nextFireTime)
                return;

            Fire(target);
            nextFireTime = Time.time + 1f / Mathf.Max(0.01f, data.fireRate);
        }

        private Transform FindNearestEnemy()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, data.range, enemyLayer);
            Transform nearest = null;
            float nearestSqrDist = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                float sqrDist = ((Vector2)hits[i].transform.position - (Vector2)transform.position).sqrMagnitude;
                if (sqrDist < nearestSqrDist)
                {
                    nearestSqrDist = sqrDist;
                    nearest = hits[i].transform;
                }
            }

            return nearest;
        }

        /// <summary>
        /// Hedefe olan açıya göre 9 kareden doğrusunu seçer. Kareler -90°(aşağı) ile +90°(yukarı)
        /// arasını, sağa bakacak şekilde kapsıyor; hedef sol tarafta ise sprite flipX ile aynalanır.
        /// </summary>
        private void FaceTarget(Transform target)
        {
            if (data.rotationFrames == null || data.rotationFrames.Length == 0)
                return;

            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            bool flip = false;
            if (angle > 90f)
            {
                angle = 180f - angle;
                flip = true;
            }
            else if (angle < -90f)
            {
                angle = -180f - angle;
                flip = true;
            }

            // Sprite sheet'te kareler yukarıdan aşağıya değil aşağıdan yukarıya sıralı;
            // bu yüzden dikey eşleme ters çevrildi (yatay/flip mantığı doğruydu, dokunulmadı).
            int frameCount = data.rotationFrames.Length;
            int index = Mathf.RoundToInt((angle + 90f) / 180f * (frameCount - 1));
            index = Mathf.Clamp(index, 0, frameCount - 1);

            visual.sprite = data.rotationFrames[index];
            visual.flipX = flip;
        }

        private void Fire(Transform target)
        {
            if (data.projectilePrefab == null)
                return;

            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
            Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            Vector3 muzzlePosition = transform.position + (Vector3)(direction * data.muzzleOffset);

            Projectile bullet = Instantiate(data.projectilePrefab, muzzlePosition, rotation);
            bullet.Configure(data.damage, data.projectileSpeed, bulletIgnoreLayers);

            if (data.fireEffectPrefab != null)
                Instantiate(data.fireEffectPrefab, muzzlePosition, rotation, transform); // silahın çocuğu: onunla birlikte hareket eder

            if (data.fireSound != null)
                AudioSource.PlayClipAtPoint(data.fireSound, muzzlePosition, data.fireVolume);
        }
    }
}
