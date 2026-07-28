using UnityEngine;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Düşmanın üstünde beliren can barı. Başlangıçta gizli — ilk hasar alınca (SetHealth
    /// çağrılınca) görünür olur, düşman ölene kadar öyle kalır. Enemy.cs bunu kontrol eder.
    ///
    /// Kurulum: Enemy prefabının altına "HealthBar" adında boş bir child obje oluştur,
    /// bu script'i ona ekle. Onun altına da iki SpriteRenderer'lı child obje daha ekle:
    /// "Background" (sprite: HPBar_back) ve "Fill" (sprite: HPBar_red), ikisini de
    /// düşmanın biraz üstüne konumlandır. Fill'i bu script'in Fill Sprite alanına sürükle.
    /// </summary>
    public class EnemyHealthBar : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer fillSprite;

        private float fullWidth;
        private float originalLocalX;

        private void Awake()
        {
            if (fillSprite != null)
            {
                fullWidth = fillSprite.sprite.bounds.size.x;
                originalLocalX = fillSprite.transform.localPosition.x;
            }

            gameObject.SetActive(false);
        }

        /// <summary>0-1 arası can oranı. İlk çağrıldığında barı görünür yapar.</summary>
        public void SetHealth(float normalizedHealth)
        {
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);

            normalizedHealth = Mathf.Clamp01(normalizedHealth);

            if (fillSprite == null)
                return;

            Vector3 scale = fillSprite.transform.localScale;
            scale.x = normalizedHealth;
            fillSprite.transform.localScale = scale;

            // Sol kenar sabit kalsın, sağdan içeri doğru küçülsün diye pozisyonu telafi ediyoruz.
            Vector3 pos = fillSprite.transform.localPosition;
            pos.x = originalLocalX - (fullWidth * (1f - normalizedHealth) / 2f);
            fillSprite.transform.localPosition = pos;
        }

        /// <summary>Ölünce (ölüm animasyonuna girince) çağrılır.</summary>
        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
