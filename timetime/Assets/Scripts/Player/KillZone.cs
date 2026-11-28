using UnityEngine;

/// <summary>
/// Zone sous le niveau (Collider2D en Is Trigger) :
/// un personnage qui tombe dedans perd une vie et réapparaît.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class KillZone : MonoBehaviour
{
    private void Reset() => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Health health))
            health.LoseLife();
    }
}
