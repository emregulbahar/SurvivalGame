using System.Collections.Generic;
using UnityEngine;
using SurvivalGame.Combat;

namespace SurvivalGame.Player
{
    /// <summary>
    /// Oyuncunun aktif silah slotlarını yönetir. Test için Inspector'daki "Başlangıç Silahları"
    /// listesine WeaponData sürükleyip Play'e basman yeterli. İleride level-up ekranı
    /// AddWeapon(weaponData) çağırarak yeni silah ekler; slotlar dolunca false döner,
    /// bu durumu level-up UI'ı "mevcut silahı yükselt" seçeneğine çevirebilir.
    /// </summary>
    public class WeaponManager : MonoBehaviour
    {
        [SerializeField] private int maxSlots = 6;
        [Tooltip("Silahların düşmanı arama sırasında bakacağı layer")]
        [SerializeField] private LayerMask enemyLayer;
        [Tooltip("Merminin çarpmaması gereken layer'lar (örn. Player)")]
        [SerializeField] private LayerMask bulletIgnoreLayers;

        [Header("Görsel")]
        [Tooltip("Silahların karakterin etrafında durduğu sabit noktaların çember yarıçapı")]
        [SerializeField] private float slotRadius = 0.9f;

        [Header("Başlangıç Silahları (test için)")]
        [Tooltip("Buraya sürüklediğin Weapon Data asset'leri oyun başlar başlamaz otomatik kuşanılır. Level-up ekranı gelene kadar test etmek için kullan.")]
        [SerializeField] private List<WeaponData> startingWeapons = new List<WeaponData>();

        private readonly List<Weapon> activeWeapons = new List<Weapon>();

        public int SlotCount => maxSlots;
        public IReadOnlyList<Weapon> ActiveWeapons => activeWeapons;

        private void Start()
        {
            if (startingWeapons.Count == 0)
                Debug.LogWarning("WeaponManager: Başlangıç Silahları listesi boş, hiç silah kuşanılmayacak.", this);

            foreach (WeaponData weapon in startingWeapons)
            {
                bool added = AddWeapon(weapon);
                Debug.Log($"WeaponManager: {(weapon != null ? weapon.weaponName : "null")} eklendi mi? {added}", this);
            }
        }

        /// <summary>Yeni bir silah ekler. Slotlar doluysa ekleyemez ve false döner.</summary>
        public bool AddWeapon(WeaponData data)
        {
            if (data == null || activeWeapons.Count >= maxSlots)
                return false;

            var slotObject = new GameObject($"Weapon_{data.weaponName}");
            slotObject.transform.SetParent(transform, worldPositionStays: false);

            Weapon weapon = slotObject.AddComponent<Weapon>();
            weapon.Initialize(data, enemyLayer, bulletIgnoreLayers, 0f, slotRadius);
            activeWeapons.Add(weapon);

            RepositionAllWeapons();
            return true;
        }

        /// <summary>
        /// Silahları o anki silah sayısına göre çember üzerine eşit aralıklarla dağıtır
        /// (maxSlots'a göre değil — az silahla hepsi tek bir yöne yığılmasın diye).
        /// </summary>
        private void RepositionAllWeapons()
        {
            for (int i = 0; i < activeWeapons.Count; i++)
            {
                float slotAngle = 360f / activeWeapons.Count * i;
                activeWeapons[i].SetSlot(slotAngle, slotRadius);
            }
        }
    }
}
