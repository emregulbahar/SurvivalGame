using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SurvivalGame.Combat;
using SurvivalGame.Player;

namespace SurvivalGame.UI
{
    /// <summary>
    /// PlayerLevel.OnLeveledUp'ı dinler: oyunu durdurur (Time.timeScale = 0), henüz sahip
    /// olunmayan silahlardan rastgele birkaçını kart olarak gösterir, seçilince WeaponManager'a
    /// ekler ve oyunu devam ettirir. Kurulum için Tools > Survival Game > Setup Level Up UI'ı çalıştır
    /// (Assets/Editor/LevelUpUISetup.cs) — panel/kartları otomatik oluşturur.
    /// </summary>
    public class LevelUpUI : MonoBehaviour
    {
        [SerializeField] private PlayerLevel playerLevel;
        [SerializeField] private WeaponManager weaponManager;
        [SerializeField] private List<WeaponData> weaponPool = new List<WeaponData>();
        [SerializeField] private GameObject panel;
        [SerializeField] private LevelUpCard[] cards;

        private void Awake()
        {
            if (playerLevel == null || weaponManager == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                {
                    if (playerLevel == null)
                        playerLevel = playerObject.GetComponent<PlayerLevel>();
                    if (weaponManager == null)
                        weaponManager = playerObject.GetComponent<WeaponManager>();
                }
            }

            if (panel != null)
                panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (playerLevel != null)
                playerLevel.OnLeveledUp += HandleLeveledUp;
        }

        private void OnDisable()
        {
            if (playerLevel != null)
                playerLevel.OnLeveledUp -= HandleLeveledUp;
        }

        private void HandleLeveledUp(int newLevel)
        {
            List<WeaponData> choices = GetRandomChoices(cards.Length);
            if (choices.Count == 0)
                return; // gösterecek yeni silah kalmadı, ekranı atla

            Time.timeScale = 0f;
            panel.SetActive(true);

            for (int i = 0; i < cards.Length; i++)
            {
                if (i < choices.Count)
                {
                    WeaponData data = choices[i];
                    cards[i].gameObject.SetActive(true);
                    cards[i].Setup(data, () => Choose(data));
                }
                else
                {
                    cards[i].gameObject.SetActive(false);
                }
            }
        }

        private void Choose(WeaponData data)
        {
            weaponManager.AddWeapon(data);
            panel.SetActive(false);
            Time.timeScale = 1f;
        }

        private List<WeaponData> GetRandomChoices(int count)
        {
            var owned = weaponManager.ActiveWeapons.Select(w => w.Data).ToHashSet();
            var available = weaponPool.Where(w => w != null && !owned.Contains(w)).ToList();

            for (int i = available.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (available[i], available[j]) = (available[j], available[i]);
            }

            return available.Take(count).ToList();
        }
    }
}
