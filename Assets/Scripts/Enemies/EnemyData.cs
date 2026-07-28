using UnityEngine;
using SurvivalGame.Pickups;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Bir düşman tipinin verisi. Her düşman için Assets içinde bir asset oluştur:
    /// Create > Survival Game > Enemy Data.
    /// </summary>
    [CreateAssetMenu(menuName = "Survival Game/Enemy Data", fileName = "NewEnemy")]
    public class EnemyData : ScriptableObject
    {
        [Header("Genel")]
        public string enemyName = "Enemy";
        public Sprite sprite;

        [Header("Hareket")]
        public float moveSpeed = 2f;

        [Header("Can")]
        public int maxHealth = 20;

        [Header("Temas Hasarı")]
        [Tooltip("Oyuncuya değince verdiği hasar")]
        public int contactDamage = 10;
        [Tooltip("Temas hasarı arasındaki bekleme süresi (saniye)")]
        public float damageInterval = 1f;

        [Header("Ödül")]
        [Tooltip("Öldürülünce düşecek XP topu prefabı")]
        public XpPickup xpPickupPrefab;
        [Tooltip("Bu XP topunun taşıyacağı XP miktarı")]
        public int xpReward = 5;
    }
}
