using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Scrying Eye: highlights every enemy that has an EnemySilhouette for a set time.
/// Put it on the item (the one with Pickable). While held, right click uses it.
/// </summary>
public class ScryingEyeItem : MonoBehaviour
{
    [Header("Scrying Eye")]
    [Tooltip("How many seconds the enemies stay highlighted")]
    [SerializeField] private float duration = 10f;

    [Header("Use")]
    [Tooltip("Use the item with right click while it is being held.")]
    [SerializeField] private bool useOnRightClickWhenHeld = true;
    [SerializeField] private bool destroyAfterUse = true;

    // Small helper object that runs the timer, so destroying the item doesn't cancel it
    private class Runner : MonoBehaviour { }

    // Unity-null once the runner is destroyed (also covers scene reloads)
    private static GameObject activeRunner;

    private Pickable pickable;

    private void Awake()
    {
        TryGetComponent(out pickable);
    }

    private void Update()
    {
        if (!useOnRightClickWhenHeld || pickable == null || !pickable.IsHeld) return;

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            Use();
    }

    public void Use()
    {
        // Already running: don't stack, and don't use up the item
        if (activeRunner != null)
        {
            Debug.Log("ScryingEyeItem: already active");
            return;
        }

        EnemySilhouette[] enemies = FindObjectsByType<EnemySilhouette>();
        if (enemies.Length == 0)
        {
            Debug.Log("ScryingEyeItem: no enemies with an EnemySilhouette found");
            return;
        }

        activeRunner = new GameObject("ScryingEyeRunner");
        activeRunner.AddComponent<Runner>().StartCoroutine(ScryRoutine(enemies, duration));

        if (destroyAfterUse)
        {
            EventManager.RaiseUsedPickableItem();
            Destroy(gameObject);
        }

    }

    private static IEnumerator ScryRoutine(EnemySilhouette[] enemies, float duration)
    {
        foreach (EnemySilhouette enemy in enemies)
        {
            if (enemy != null) enemy.SetHighlighted(true);
        }

        Debug.Log($"Scrying Eye ON for {duration}s ({enemies.Length} enemies)");

        yield return new WaitForSeconds(duration);

        foreach (EnemySilhouette enemy in enemies)
        {
            if (enemy != null) enemy.SetHighlighted(false);
        }

        Debug.Log("Scrying Eye OFF");

        Destroy(activeRunner);
        activeRunner = null;
    }
}