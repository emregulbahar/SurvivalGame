using UnityEngine;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Enemy prefabını oyun başladığında ve ardından düzenli aralıklarla, oyuncunun etrafında
    /// rastgele bir noktada otomatik spawn eder. Sahneye elle Enemy sürüklemeye gerek kalmaz —
    /// sadece Enemy Prefab alanına Assets/Prefab/Enemy.prefab'ı sürüklemen yeterli.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private Transform player;
        [Tooltip("Oyuncudan bu kadar uzaklıkta, rastgele bir yönde spawn eder")]
        [SerializeField] private float spawnDistance = 10f;
        [Tooltip("Kaç saniyede bir yeni düşman spawn edilsin")]
        [SerializeField] private float spawnInterval = 3f;

        private float nextSpawnTime;

        private void Awake()
        {
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                    player = playerObject.transform;
            }

            if (enemyPrefab == null)
                Debug.LogError("EnemySpawner: Enemy Prefab atanmamış.", this);
            if (player == null)
                Debug.LogError("EnemySpawner: Player bulunamadı (Player objesinin Tag'i 'Player' mı?).", this);
        }

        private void Update()
        {
            if (enemyPrefab == null || player == null || Time.time < nextSpawnTime)
                return;

            nextSpawnTime = Time.time + spawnInterval;
            SpawnEnemy();
        }

        private void SpawnEnemy()
        {
            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            Vector3 spawnPosition = player.position + (Vector3)(randomDirection * spawnDistance);
            Enemy enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            Debug.Log($"EnemySpawner: düşman spawn edildi -> {spawnPosition}", enemy);
        }
    }
}
