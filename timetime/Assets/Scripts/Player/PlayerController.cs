using System;
using UnityEngine;

/// <summary>
/// Déplacement et saut d'un personnage (vue de côté, Rigidbody2D).
/// Contrôles : Q/A gauche, D droite, S accroupi, Espace saut, Z/W interagir.
/// Un personnage non contrôlé est piloté par le CharacterSwitcher (suivi du groupe).
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterStats stats;

    [Header("Détection du sol")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new(0.4f, 0.08f);

    [Header("Accroupi")]
    [SerializeField, Range(0.1f, 1f)] private float crouchSpeedMultiplier = 0.5f;

    private Rigidbody2D rb;
    private Health health;

    private float moveInput;
    private bool jumpRequested;

    public CharacterStats Stats => stats;
    public Health Health => health;
    public bool IsControlled { get; private set; }
    public bool IsGrounded { get; private set; }
    public bool IsCrouching { get; private set; }
    public int FacingDirection { get; private set; } = 1;

    /// <summary>Touche d'interaction pressée (Z/W) par le joueur.</summary>
    public event Action InteractPressed;

    private Vector2 Velocity
    {
#if UNITY_6000_0_OR_NEWER
        get => rb.linearVelocity;
        set => rb.linearVelocity = value;
#else
        get => rb.velocity;
        set => rb.velocity = value;
#endif
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        rb.freezeRotation = true;
    }

    private void Start()
    {
        if (stats != null) health.Initialize(stats.maxHealth);
    }

    /// <summary>Appelé par le CharacterSwitcher pour donner/retirer la main au joueur.</summary>
    public void SetControlled(bool controlled)
    {
        IsControlled = controlled;
        if (!controlled)
        {
            jumpRequested = false;
            IsCrouching = false;
        }
    }

    /// <summary>Entrée simulée pour un personnage suiveur.</summary>
    public void SetFollowerInput(float horizontal, bool jump)
    {
        if (IsControlled) return;
        moveInput = Mathf.Clamp(horizontal, -1f, 1f);
        if (jump) jumpRequested = true;
    }

    private void Update()
    {
        if (health.IsDead) return;

        if (IsControlled) ReadPlayerInput();
        else IsCrouching = false;
    }

    private void ReadPlayerInput()
    {
        // Clavier AZERTY / QWERTY : Q ou A pour aller à gauche
        float left = Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.A) ? -1f : 0f;
        float right = Input.GetKey(KeyCode.D) ? 1f : 0f;
        moveInput = left + right;

        IsCrouching = Input.GetKey(KeyCode.S) && IsGrounded;

        if (Input.GetKeyDown(KeyCode.Space)) jumpRequested = true;

        if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.W))
            InteractPressed?.Invoke();
    }

    private void FixedUpdate()
    {
        if (stats == null || health.IsDead) return;

        IsGrounded = CheckGrounded();

        var (speed, jumpHeight) = stats.Movement;
        float currentSpeed = IsCrouching ? speed * crouchSpeedMultiplier : speed;

        Vector2 v = Velocity;
        v.x = moveInput * currentSpeed;

        if (jumpRequested && IsGrounded && !IsCrouching)
        {
            // v = sqrt(2 * g * h) pour atteindre exactement la hauteur de saut voulue
            float gravity = Mathf.Abs(Physics2D.gravity.y * rb.gravityScale);
            v.y = Mathf.Sqrt(2f * gravity * jumpHeight);
        }
        jumpRequested = false;

        Velocity = v;
        UpdateFacing();
    }

    private bool CheckGrounded()
    {
        if (groundCheck == null) return false;
        return Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundMask) != null;
    }

    private void UpdateFacing()
    {
        if (Mathf.Abs(moveInput) < 0.01f) return;

        int dir = moveInput > 0 ? 1 : -1;
        if (dir == FacingDirection) return;

        FacingDirection = dir;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * dir;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}
