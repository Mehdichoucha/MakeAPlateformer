using UnityEngine;

/// <summary>
/// Statistiques d'un personnage (une instance d'asset par personnage).
/// Clic droit dans le Project > Create > TimeGangingUp > Character Stats.
/// Les valeurs sont saisies en cm / cm/s comme dans le GDD, et converties en unités Unity (1 unité = 100 cm).
/// </summary>
[CreateAssetMenu(fileName = "NewCharacterStats", menuName = "TimeGangingUp/Character Stats")]
public class CharacterStats : ScriptableObject
{
    private const float CmPerUnit = 100f;

    [Header("Identité")]
    public string displayName = "Personnage";

    [Header("Survie")]
    [Min(1)] public int maxHealth = 5;

    [Header("Déplacement (cm)")]
    public float speedCmPerSec = 450f;
    public float jumpHeightCm = 100f;

    [Header("Attaque")]
    public float attacksPerSecond = 2f;
    public float attackRangeCm = 40f;

    // Conversions en unités Unity
    public float Speed => speedCmPerSec / CmPerUnit;
    public float JumpHeight => jumpHeightCm / CmPerUnit;
    public float AttackRange => attackRangeCm / CmPerUnit;
    public float AttackCooldown => attacksPerSecond > 0f ? 1f / attacksPerSecond : float.PositiveInfinity;

    /// <summary>Retourne vitesse et hauteur de saut dans un tuple nommé.</summary>
    public (float speed, float jumpHeight) Movement => (Speed, JumpHeight);
}
