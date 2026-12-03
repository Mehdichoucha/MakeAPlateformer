using System;
using UnityEngine;

/// <summary>
/// Santé et vies d'un personnage.
/// - Se blesser : perte de PV (attaque ennemie ou environnement).
/// - Chuter hors du niveau : perte d'une vie + réapparition.
/// - Défaite : plus aucune vie ou plus aucun PV.
/// </summary>
public class Health : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float invulnerabilityTime = 0.5f;

    private int maxHealth = 1;
    private int currentHealth;
    private int lives;
    private float invulnerableUntil;
    private Vector3 respawnPoint;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public int Lives => lives;
    public bool IsDead { get; private set; }

    /// <summary>(PV actuels, PV max)</summary>
    public event Action<int, int> HealthChanged;
    public event Action<int> LivesChanged;
    /// <summary>Déclenché quand le personnage perd la partie.</summary>
    public event Action Died;

    private void Awake()
    {
        lives = maxLives;
        respawnPoint = transform.position;
    }

    /// <summary>Appelé au démarrage avec les stats du personnage.</summary>
    public void Initialize(int health)
    {
        maxHealth = Mathf.Max(1, health);
        currentHealth = maxHealth;
        HealthChanged?.Invoke(currentHealth, maxHealth);
        LivesChanged?.Invoke(lives);
    }

    public void SetRespawnPoint(Vector3 position) => respawnPoint = position;

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0 || Time.time < invulnerableUntil) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        invulnerableUntil = Time.time + invulnerabilityTime;
        HealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth == 0) Die();
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    /// <summary>Chute hors du niveau : une vie en moins, puis réapparition.</summary>
    public void LoseLife()
    {
        if (IsDead) return;

        lives--;
        LivesChanged?.Invoke(lives);

        if (lives <= 0)
        {
            Die();
            return;
        }

        Respawn();
    }

    private void Respawn()
    {
        transform.position = respawnPoint;
        if (TryGetComponent(out Rigidbody2D rb))
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
        }
        currentHealth = maxHealth;
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        IsDead = true;
        Died?.Invoke();
    }
}
