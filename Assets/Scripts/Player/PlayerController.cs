using UnityEngine;
using UnityEngine.InputSystem;

namespace SurvivalGame.Player
{
    /// <summary>
    /// Roguelike top-down shooter için oyuncu hareketi (Brotato tarzı: oyuncu sadece hareket eder,
    /// ateş etme WeaponManager/Weapon üzerinden otomatik yapılır — burada yok).
    /// - WASD / sol stick ile hareket
    /// - Animator'a Speed / Dead / DeathIndex parametrelerini besler
    ///
    /// Animator kurulumu için: Tools > Survival Game > Setup Player Animations menüsünü çalıştır
    /// (Assets/Editor/PlayerAnimationSetup.cs) — Walk1/2/3 döngüsünü ve Death1/2/3'ü otomatik kurar.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(PlayerHealth))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Input Actions")]
        [Tooltip("InputSystem_Actions asset'indeki Player/Move action'ı")]
        [SerializeField] private InputActionReference moveAction;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float acceleration = 30f;
        [SerializeField] private float deceleration = 35f;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int DeadHash = Animator.StringToHash("Dead");
        private static readonly int DeathIndexHash = Animator.StringToHash("DeathIndex");

        private Rigidbody2D rb;
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private PlayerHealth health;

        private Vector2 moveInput;
        private bool canControl = true;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            health = GetComponent<PlayerHealth>();

            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            if (moveAction == null)
            {
                Debug.LogError("PlayerController: Move Action Inspector'dan atanmamış.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            moveAction.action.Enable();
            health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            moveAction.action.Disable();
            health.OnDied -= HandleDied;
        }

        private void Update()
        {
            if (!canControl)
                return;

            moveInput = moveAction.action.ReadValue<Vector2>();

            if (Mathf.Abs(moveInput.x) > 0.01f)
                spriteRenderer.flipX = moveInput.x < 0f;

            animator.SetFloat(SpeedHash, moveInput.magnitude);
        }

        private void FixedUpdate()
        {
            if (!canControl)
            {
                rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, Vector2.zero, deceleration * Time.fixedDeltaTime);
                return;
            }

            Vector2 targetVelocity = moveInput.normalized * moveSpeed;
            float rate = targetVelocity.sqrMagnitude > 0.01f ? acceleration : deceleration;
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, rate * Time.fixedDeltaTime);
        }

        private void HandleDied()
        {
            canControl = false;
            moveInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;

            animator.SetInteger(DeathIndexHash, Random.Range(0, 3)); // Death1/Death2/Death3 arasından rastgele seç
            animator.SetTrigger(DeadHash);
        }
    }
}
