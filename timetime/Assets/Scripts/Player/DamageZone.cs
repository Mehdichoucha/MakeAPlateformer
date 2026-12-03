using UnityEngine;

/// <summary>
/// Danger de l'environnement (laser, électricité…) : inflige des dégâts au contact.
/// Collider2D en Is Trigger.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DamageZone : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void Reset() => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.TryGetComponent(out Health health))
            health.TakeDamage(damage);
    }
}
