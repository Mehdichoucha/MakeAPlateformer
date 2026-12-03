using System.Collections;
using UnityEngine;

/// <summary>
/// Caméra 2D vue de côté.
/// - Centrée sur le personnage joué, fluide à l'horizontale.
/// - Déplacement par segment (étage) à la verticale.
/// - Bornes de niveau et focus temporaire sur un élément (mécanisme, cinématique…).
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private CharacterSwitcher switcher;
    [SerializeField] private Transform target;

    [Header("Suivi horizontal")]
    [SerializeField] private float horizontalSmoothTime = 0.15f;

    [Header("Segments verticaux (étages)")]
    [SerializeField] private float floorHeight = 8f;
    [SerializeField] private float floorOriginY = 0f;
    [SerializeField] private float verticalSmoothTime = 0.25f;

    [Header("Bornes du niveau")]
    [SerializeField] private bool useBounds = true;
    [SerializeField] private float minX = -50f;
    [SerializeField] private float maxX = 50f;

    private Camera cam;
    private float velocityX;
    private float velocityY;
    private Coroutine focusRoutine;
    private Transform focusTarget;

    private void Awake() => cam = GetComponent<Camera>();

    private void OnEnable()
    {
        if (switcher != null) switcher.CharacterChanged += OnCharacterChanged;
    }

    private void OnDisable()
    {
        if (switcher != null) switcher.CharacterChanged -= OnCharacterChanged;
    }

    private void OnCharacterChanged(PlayerController character) => target = character.transform;

    private void LateUpdate()
    {
        Transform followed = focusTarget != null ? focusTarget : target;
        if (followed == null) return;

        Vector3 pos = transform.position;

        // Horizontal : suivi fluide, centré sur la cible
        float targetX = followed.position.x;
        if (useBounds && focusTarget == null)
        {
            float halfWidth = cam.orthographicSize * cam.aspect;
            targetX = Mathf.Clamp(targetX, minX + halfWidth, maxX - halfWidth);
        }
        pos.x = Mathf.SmoothDamp(pos.x, targetX, ref velocityX, horizontalSmoothTime);

        // Vertical : saute d'un étage à l'autre
        int floor = Mathf.FloorToInt((followed.position.y - floorOriginY) / floorHeight);
        float targetY = floorOriginY + floor * floorHeight + floorHeight * 0.5f;
        pos.y = Mathf.SmoothDamp(pos.y, targetY, ref velocityY, verticalSmoothTime);

        transform.position = pos;
    }

    /// <summary>Montre un autre élément pendant 'duration' secondes puis revient au joueur.</summary>
    public void FocusOn(Transform element, float duration)
    {
        if (focusRoutine != null) StopCoroutine(focusRoutine);
        focusRoutine = StartCoroutine(FocusRoutine(element, duration));
    }

    private IEnumerator FocusRoutine(Transform element, float duration)
    {
        focusTarget = element;
        yield return new WaitForSeconds(duration);
        focusTarget = null;
        focusRoutine = null;
    }
}
