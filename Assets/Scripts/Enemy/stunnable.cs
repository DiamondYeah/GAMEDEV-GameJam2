using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Add to any enemy that has a NavMeshAgent. Call Stun(seconds) to freeze it in place;
/// it recovers on its own, so nothing else needs to "remove" the stun.
/// </summary>
public class Stunnable : MonoBehaviour
{
    [Tooltip("Other scripts to switch off while stunned, e.g. your enemy AI script " +
             "(prevents it calling SetDestination on a disabled agent).")]
    [SerializeField] private Behaviour[] disableWhileStunned;

    private NavMeshAgent agent;
    private Animator animator;
    private Coroutine stunRoutine;

    public bool IsStunned { get; private set; }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    public void Stun(float duration)
    {
        // Hit again while stunned: restart the timer.
        if (stunRoutine != null) StopCoroutine(stunRoutine);
        stunRoutine = StartCoroutine(StunRoutine(duration));
    }

    private IEnumerator StunRoutine(float duration)
    {
        EventManager.RaiseStunnedEnemy();

        SetStunned(true);
        yield return new WaitForSeconds(duration);
        SetStunned(false);
        stunRoutine = null;
    }

    private void SetStunned(bool stunned)
    {
        IsStunned = stunned;

        if (agent != null) agent.enabled = !stunned;

        foreach (var b in disableWhileStunned)
            if (b != null) b.enabled = !stunned;

        // Freeze animations too (remove if you don't want that).
        if (animator != null) animator.speed = stunned ? 0f : 1f;
    }
}