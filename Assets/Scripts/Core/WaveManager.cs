using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>
    /// Oyunun süre/wave yapısı: zaman geçtikçe düşman spawn aralığını kısaltır ve
    /// düşman can/hasar/XP'sini güçlendirir. EnemySpawner ve Enemy bunu WaveManager.Instance
    /// üzerinden okur — sahneye BİR KERE, boş bir objeye eklenir, başka bağlantı gerekmez.
    /// Varsayılan ayarlar 30 wave x 20sn = ~10 dakikalık bir run için düşünüldü;
    /// bunlar başlangıç noktası, gerçek denge playtest ile ayarlanmalı.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        public static WaveManager Instance { get; private set; }

        [Header("Süre Yapısı")]
        [Tooltip("Her wave kaç saniye sürsün")]
        [SerializeField] private float waveDuration = 20f;

        [Header("Spawn Hızlanması")]
        [Tooltip("Başlangıç spawn aralığı (saniye)")]
        [SerializeField] private float baseSpawnInterval = 3f;
        [Tooltip("Her wave spawn aralığı bu oranla çarpılır (0.88 = %12 hızlanma)")]
        [SerializeField] private float spawnIntervalMultiplierPerWave = 0.88f;
        [SerializeField] private float minSpawnInterval = 0.3f;

        [Header("Düşman Güçlenmesi")]
        [Tooltip("Her wave düşman can/hasar/XP'si bu oranla çarpılır (1.10 = %10 güçlenme)")]
        [SerializeField] private float statMultiplierPerWave = 1.10f;

        public float ElapsedTime { get; private set; }
        public int CurrentWave { get; private set; } = 1;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            ElapsedTime += Time.deltaTime;
            CurrentWave = Mathf.FloorToInt(ElapsedTime / waveDuration) + 1;
        }

        public float GetCurrentSpawnInterval()
        {
            float interval = baseSpawnInterval * Mathf.Pow(spawnIntervalMultiplierPerWave, CurrentWave - 1);
            return Mathf.Max(minSpawnInterval, interval);
        }

        public float GetCurrentStatMultiplier()
        {
            return Mathf.Pow(statMultiplierPerWave, CurrentWave - 1);
        }
    }
}
