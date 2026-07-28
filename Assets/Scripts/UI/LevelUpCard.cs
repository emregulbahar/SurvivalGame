using System;
using UnityEngine;
using UnityEngine.UI;
using SurvivalGame.Combat;

namespace SurvivalGame.UI
{
    /// <summary>
    /// Level-up ekranındaki tek bir silah seçim kartı: ikon + isim + tıklanabilir buton.
    /// LevelUpUI tarafından çalışma zamanında Setup() ile doldurulur.
    /// </summary>
    public class LevelUpCard : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Text nameText;
        [SerializeField] private Button button;

        public void Setup(WeaponData data, Action onChosen)
        {
            if (nameText != null)
                nameText.text = data.weaponName;

            if (icon != null && data.rotationFrames != null && data.rotationFrames.Length > 0)
                icon.sprite = data.rotationFrames[data.rotationFrames.Length / 2];

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onChosen());
        }
    }
}
