using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gère le changement de personnage (touches 1-2-3-4) et le suivi du groupe.
/// Les personnages non joués suivent à ~200 cm de distance (en file indienne).
/// Ordre attendu dans la liste : 1 Cowboy, 2 Ninja, 3 Pugiliste, 4 Chevalier.
/// </summary>
public class CharacterSwitcher : MonoBehaviour
{
    [SerializeField] private PlayerController[] characters = new PlayerController[4];
    [SerializeField] private int startIndex = 0;

    [Header("Suivi du groupe")]
    [SerializeField] private float followDistance = 2f;      // 200 cm
    [SerializeField] private float followTolerance = 0.25f;
    [SerializeField] private float followJumpHeightDelta = 0.6f;

    private readonly List<PlayerController> followers = new();

    public PlayerController Active { get; private set; }
    public int ActiveIndex { get; private set; } = -1;

    /// <summary>Déclenché à chaque changement de personnage actif.</summary>
    public event Action<PlayerController> CharacterChanged;

    private void Start()
    {
        foreach (var c in characters)
            if (c != null) c.Health.Died += OnCharacterDied;

        Switch(startIndex);
    }

    private void OnDestroy()
    {
        foreach (var c in characters)
            if (c != null) c.Health.Died -= OnCharacterDied;
    }

    private void Update()
    {
        for (int i = 0; i < characters.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
                Switch(i);
        }
    }

    private void FixedUpdate()
    {
        UpdateFollowers();
    }

    public void Switch(int index)
    {
        if (index < 0 || index >= characters.Length) return;
        var next = characters[index];
        if (next == null || next == Active || next.Health.IsDead) return;

        // L'ancien personnage se joint au groupe en retrait (en tête de file)
        if (Active != null)
        {
            Active.SetControlled(false);
            followers.Insert(0, Active);
        }

        followers.Remove(next);
        next.SetControlled(true);

        Active = next;
        ActiveIndex = index;

        CharacterChanged?.Invoke(Active);
    }

    private void UpdateFollowers()
    {
        Transform target = Active != null ? Active.transform : null;

        foreach (var follower in followers)
        {
            if (follower == null || target == null || follower.Health.IsDead) continue;

            float dx = target.position.x - follower.transform.position.x;
            float dy = target.position.y - follower.transform.position.y;

            // Avance seulement si trop loin, s'arrête sinon
            float move = Mathf.Abs(dx) > followDistance + followTolerance ? Mathf.Sign(dx) : 0f;
            bool jump = move != 0f && dy > followJumpHeightDelta;

            follower.SetFollowerInput(move, jump);

            // Le suivant dans la file suit le précédent
            target = follower.transform;
        }
    }

    private void OnCharacterDied()
    {
        // Défaite : à brancher sur ton GameManager (écran Game Over, rechargement…)
        Debug.Log("Un personnage est mort : défaite.");
    }
}
