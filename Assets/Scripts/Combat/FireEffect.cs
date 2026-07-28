using UnityEngine;
#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
#endif

namespace SurvivalGame.Combat
{
    /// <summary>
    /// Ateş edince namlu ucunda beliren, karelerini sırayla oynatıp bitince kendini yok eden
    /// tek seferlik görsel efekt (namlu alevi vb.). Assets/Sprites/3 Effects içindeki
    /// 1_1.png/1_2.png... gibi bir sheet'i Source Sheet'e sürükleyip sağ tık menüsünden
    /// "Kareleri Sprite Sheet'ten Yükle" seçilir. WeaponData.fireEffectPrefab'a atanır.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class FireEffect : MonoBehaviour
    {
        [Tooltip("Assets/Sprites/3 Effects içindeki efekt PNG'si (örn. 1_1.png)")]
        [SerializeField] private Texture2D sourceSheet;
        [Tooltip("'Kareleri Sprite Sheet'ten Yükle' ile otomatik doldurulur, elle dokunma")]
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float frameRate = 24f;

        [Tooltip("Sprite çizimi ateş yönüne (sağa) bakmıyorsa düzelt: sağa bakan=0, yukarı bakan=-90, aşağı bakan=90")]
        [SerializeField] private float spriteAngleOffset = 0f;

        private SpriteRenderer spriteRenderer;
        private int frameIndex;
        private float timer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sortingOrder = 6; // silahın da üstünde görünsün

            if (spriteAngleOffset != 0f)
                transform.Rotate(0f, 0f, spriteAngleOffset);

            if (frames == null || frames.Length == 0)
            {
                Destroy(gameObject);
                return;
            }

            spriteRenderer.sprite = frames[0];
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer < 1f / frameRate)
                return;

            timer = 0f;
            frameIndex++;

            if (frameIndex >= frames.Length)
            {
                Destroy(gameObject);
                return;
            }

            spriteRenderer.sprite = frames[frameIndex];
        }

#if UNITY_EDITOR
        [ContextMenu("Kareleri Sprite Sheet'ten Yükle")]
        private void LoadFramesFromSheet()
        {
            if (sourceSheet == null)
            {
                Debug.LogError("Önce Source Sheet alanına efektin PNG'sini sürükle.", this);
                return;
            }

            string path = AssetDatabase.GetAssetPath(sourceSheet);
            frames = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderBy(s => s.name)
                .ToArray();

            EditorUtility.SetDirty(this);
            Debug.Log($"FireEffect: {frames.Length} kare yüklendi.", this);
        }
#endif
    }
}
