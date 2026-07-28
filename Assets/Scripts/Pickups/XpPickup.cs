using UnityEngine;
using SurvivalGame.Player;

namespace SurvivalGame.Pickups
{
    /// <summary>
    /// Düşman ölünce sahneye düşen XP topu. Collider/trigger kullanmaz — her frame oyuncuya
    /// olan mesafeyi ölçer; oyuncu "Attract Radius" içine girince topu kendine çeker,
    /// yeterince yaklaşınca toplar ve PlayerLevel'e XP ekler. Frames doluysa küçük bir
    /// parlama/nabız animasyonu oynatır (Assets/Sprites/XP/1-5.png).
    /// Bir prefab yap (SpriteRenderer + bu script), EnemyData'daki Xp Pickup Prefab'a sürükle.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class XpPickup : MonoBehaviour
    {
        [SerializeField] private int xpAmount = 5;
        [SerializeField] private float attractRadius = 3f;
        [SerializeField] private float attractSpeed = 8f;
        [SerializeField] private float collectDistance = 0.25f;

        [Header("Animasyon")]
        [Tooltip("Assets/Sprites/XP/1.png ... 5.png sırasıyla buraya sürüklenir")]
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float frameRate = 8f;

        private SpriteRenderer spriteRenderer;
        private Transform player;
        private PlayerLevel playerLevel;
        private bool attracting;
        private float animTimer;
        private int frameIndex;

        /// <summary>Enemy.cs tarafından spawn edildikten hemen sonra çağrılır.</summary>
        public void Configure(int amount)
        {
            xpAmount = amount;
        }

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();

            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
                playerLevel = playerObject.GetComponent<PlayerLevel>();
            }
        }

        private void Update()
        {
            AnimateFrames();

            if (player == null)
                return;

            float distance = Vector2.Distance(transform.position, player.position);

            if (!attracting && distance <= attractRadius)
                attracting = true;

            if (!attracting)
                return;

            transform.position = Vector2.MoveTowards(transform.position, player.position, attractSpeed * Time.deltaTime);

            if (distance <= collectDistance)
                Collect();
        }

        private void AnimateFrames()
        {
            if (frames == null || frames.Length == 0)
                return;

            animTimer += Time.deltaTime;
            if (animTimer < 1f / frameRate)
                return;

            animTimer = 0f;
            frameIndex = (frameIndex + 1) % frames.Length;
            spriteRenderer.sprite = frames[frameIndex];
        }

        private void Collect()
        {
            if (playerLevel != null)
                playerLevel.AddExperience(xpAmount);

            Destroy(gameObject);
        }
    }
}
