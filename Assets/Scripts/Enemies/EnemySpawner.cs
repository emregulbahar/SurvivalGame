using System.Collections.Generic;
using UnityEngine;
using SurvivalGame.Core;

namespace SurvivalGame.Enemies
{
    /// <summary>
    /// Enemy Prefabs listesinden rastgele birini seçip oyun başladığında ve ardından düzenli
    /// aralıklarla, oyuncunun etrafında rastgele bir noktada otomatik spawn eder. Sahneye elle
    /// Enemy sürüklemeye gerek kalmaz — Enemy Prefabs listesine istediğin kadar düşman prefabı
    /// sürükleyebilirsin, hepsi karışık şekilde spawn olur.
    /// Sahnede WaveManager varsa spawn hızı ve düşman gücü ona göre zamanla artar;
    /// yoksa sabit Spawn Interval kullanılır (WaveManager olmadan da çalışır).
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [Tooltip("Spawn olabilecek düşman prefabları — birden fazla eklersen karışık spawn olurlar")]
        [SerializeField] private List<Enemy> enemyPrefabs = new List<Enemy>();
        [SerializeField] private Transform player;
        [Tooltip("Oyuncudan bu kadar uzaklıkta, rastgele bir yönde spawn eder")]
        [SerializeField] private float spawnDistance = 10f;
        [Tooltip("WaveManager sahnede yoksa kullanılacak sabit spawn aralığı")]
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

            if (enemyPrefabs.Count == 0)
                Debug.LogError("EnemySpawner: Enemy Prefabs listesi boş.", this);
            if (player == null)
                Debug.LogError("EnemySpawner: Player bulunamadı (Player objesinin Tag'i 'Player' mı?).", this);
        }

        private void Update()
        {
            if (enemyPrefabs.Count == 0 || player == null || Time.time < nextSpawnTime)
                return;

            float interval = WaveManager.Instance != null ? WaveManager.Instance.GetCurrentSpawnInterval() : spawnInterval;
            nextSpawnTime = Time.time + interval;
            SpawnEnemy();
        }

        private void SpawnEnemy()
        {
            Enemy prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];

            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            Vector3 spawnPosition = player.position + (Vector3)(randomDirection * spawnDistance);
            Enemy enemy = Instantiate(prefab, spawnPosition, Quaternion.identity);

            float multiplier = WaveManager.Instance != null ? WaveManager.Instance.GetCurrentStatMultiplier() : 1f;
            enemy.ApplyDifficultyMultiplier(multiplier);
        }
    }
}
