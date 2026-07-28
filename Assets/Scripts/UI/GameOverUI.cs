using UnityEngine;
using UnityEngine.SceneManagement;
using SurvivalGame.Player;

namespace SurvivalGame.UI
{
    /// <summary>
    /// PlayerHealth.OnDied'i dinler: ölüm animasyonunun oynaması için kısa bir süre bekler,
    /// karakteri haritadan gizler, oyunu durdurur (Time.timeScale = 0) ve "Tekrar Dene"
    /// popup'ını açar. Retry() sahneyi yeniden yükler.
    /// Kurulum için Tools > Survival Game > Setup Game Over UI'ı çalıştır
    /// (Assets/Editor/GameOverUISetup.cs) — panel/buton otomatik oluşturulur.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private GameObject panel;
        [Tooltip("Ölüm animasyonunun oynaması için beklenecek süre (saniye)")]
        [SerializeField] private float delayBeforeShow = 1.2f;

        private void Awake()
        {
            if (playerHealth == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                    playerHealth = playerObject.GetComponent<PlayerHealth>();
            }

            if (panel != null)
                panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (playerHealth != null)
                playerHealth.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            if (playerHealth != null)
                playerHealth.OnDied -= HandleDied;
        }

        private void HandleDied()
        {
            Invoke(nameof(ShowPanel), delayBeforeShow);
        }

        private void ShowPanel()
        {
            if (playerHealth != null)
                playerHealth.gameObject.SetActive(false); // haritadan kaybolsun

            if (panel != null)
                panel.SetActive(true);

            Time.timeScale = 0f;
        }

        /// <summary>Tekrar Dene butonuna bağlanır (editor tool tarafından otomatik).</summary>
        public void Retry()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
