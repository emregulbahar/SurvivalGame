using System;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>
    /// Oyuncunun XP/level takibi. Enemy.cs öldüğünde AddExperience() çağırır.
    /// Level atlayınca OnLeveledUp fırlatılır, LevelUpUI bunu dinleyip seçim ekranını açar.
    /// </summary>
    public class PlayerLevel : MonoBehaviour
    {
        [Tooltip("1. seviyeden 2.ye çıkmak için gereken XP")]
        [SerializeField] private int baseXpToLevel = 15;
        [Tooltip("Her seviyede gereken XP bu oranla artar (WaveManager'daki düşman güçlenmesiyle dengeli)")]
        [SerializeField] private float xpGrowthPerLevel = 1.15f;

        public int Level { get; private set; } = 1;
        public int CurrentXp { get; private set; }
        public int XpToNextLevel { get; private set; }

        public event Action<int> OnLeveledUp;
        public event Action<int, int> OnXpChanged;

        private void Awake()
        {
            XpToNextLevel = baseXpToLevel;
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0)
                return;

            CurrentXp += amount;
            while (CurrentXp >= XpToNextLevel)
            {
                CurrentXp -= XpToNextLevel;
                Level++;
                XpToNextLevel = Mathf.RoundToInt(baseXpToLevel * Mathf.Pow(xpGrowthPerLevel, Level - 1));
                OnLeveledUp?.Invoke(Level);
            }

            OnXpChanged?.Invoke(CurrentXp, XpToNextLevel);
        }
    }
}
