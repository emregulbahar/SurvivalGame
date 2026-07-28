using UnityEngine;
#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
#endif

namespace SurvivalGame.Combat
{
    /// <summary>
    /// Bir silah tipinin verisi (Brotato'daki silah kartları gibi düşün).
    /// Her silah için Assets içinde bir asset oluştur: Create > Survival Game > Weapon Data.
    /// Level-up ekranı bu asset'lerden birini WeaponManager.AddWeapon() ile oyuncuya verir.
    /// </summary>
    [CreateAssetMenu(menuName = "Survival Game/Weapon Data", fileName = "NewWeapon")]
    public class WeaponData : ScriptableObject
    {
        [Header("Genel")]
        public string weaponName = "Weapon";
        [Tooltip("Level-up seçim ekranındaki kartta gösterilecek ikon")]
        public Sprite icon;

        [Header("Görsel (9 karelik dönme sprite sheet)")]
        [Tooltip("Assets/Sprites/Weapons içindeki silah PNG'si (örn. 1.png)")]
        public Texture2D rotationSheet;
        [Tooltip("Rotation Sheet'i atadıktan sonra sağ üstteki ⋮ menüsünden 'Kareleri Sprite Sheet'ten Yükle' seç, buraya elle dokunma")]
        public Sprite[] rotationFrames;

        [Header("Ateş")]
        public Projectile projectilePrefab;
        [Tooltip("Saniyede kaç atış")]
        public float fireRate = 1f;
        [Tooltip("Hedef arama mesafesi (birim)")]
        public float range = 6f;
        public int damage = 10;
        public float projectileSpeed = 12f;
        [Tooltip("Silahın merkezinden namlu ucuna kadar mesafe — mermi/efekt buradan çıkar")]
        public float muzzleOffset = 0.3f;

        [Header("Efekt")]
        [Tooltip("Ateş edince namlu ucunda beliren görsel efekt prefabı (namlu alevi vb.)")]
        public GameObject fireEffectPrefab;

        [Header("Ses (opsiyonel)")]
        [Tooltip("Ateş edince çalacak ses")]
        public AudioClip fireSound;
        [Range(0f, 1f)]
        public float fireVolume = 1f;

#if UNITY_EDITOR
        [ContextMenu("Kareleri Sprite Sheet'ten Yükle")]
        private void LoadFramesFromSheet()
        {
            if (rotationSheet == null)
            {
                Debug.LogError("Önce Rotation Sheet alanına silahın PNG'sini sürükle.", this);
                return;
            }

            string path = AssetDatabase.GetAssetPath(rotationSheet);
            rotationFrames = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderBy(s => s.name)
                .ToArray();

            EditorUtility.SetDirty(this);
            Debug.Log($"{weaponName}: {rotationFrames.Length} kare yüklendi.", this);
        }
#endif
    }
}
