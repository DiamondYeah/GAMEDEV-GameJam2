using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class enemyMovement : MonoBehaviour
{
    public Transform alertTarget;
    private NavMeshAgent agent;
    private float distance;
    private int alertLevel = 0;
    private Vector3 passiveTarget;
    public float minRadius = 3f;
    public float maxRadius = 8f;
    public float sampleDistance = 2f;
    public int maxAttempts = 15;
    public float playerDetectionRange = 22f;

    private bool hasDetectedPlayer = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.isStopped = false;
        TryGetRandomPoint(out passiveTarget);

    }

    // Update is called once per frame
    void Update()
    {
        distance = Vector3.Distance(alertTarget.position, transform.position);

        bool alarmActive = MonitorErrorManager.Instance != null && MonitorErrorManager.Instance.GetState(MonitorSystem.Alarm).isBroken;

        if (distance <= playerDetectionRange || alertLevel == 1 || alarmActive)
        {

            if(agent.enabled)
            {
                agent.SetDestination(alertTarget.position);
            }


            if (!hasDetectedPlayer)
            { 
                EventManager.RaiseFoundPlayerLocation();
                hasDetectedPlayer = true;
            }

        }
        else
        {
            if (Vector3.Distance(transform.position, passiveTarget) < 3f)
            {
                TryGetRandomPoint(out passiveTarget);
            }

            if (agent.enabled)
            {
                agent.SetDestination(passiveTarget);
            }

            if (hasDetectedPlayer)
            {
                EventManager.RaiseLostPlayerLocation();
                hasDetectedPlayer = false;
            }

        }
    }

    public bool TryGetRandomPoint(out Vector3 result)
    {
        Vector3 center = transform.position;

        for (int i = 0; i < maxAttempts; i++)
        {
            float angle = Random.value * Mathf.PI * 2f;
            float distance = Mathf.Sqrt(Random.Range(minRadius * minRadius, maxRadius * maxRadius));

            Vector3 candidate = new Vector3(
                center.x + Mathf.Cos(angle) * distance,
                center.y,
                center.z + Mathf.Sin(angle) * distance
            );

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, sampleDistance, agent.areaMask))
            {
                if ((hit.position - center).sqrMagnitude >= minRadius * minRadius)
                {
                    result = hit.position;
                    return true;
                }
            }
        }

        result = center;
        return false;
    }

    IEnumerator alertDuration()
    {
        yield return new WaitForSeconds(10f);
        alertLevel = 0;
        Debug.Log("Alert level reset to 0");
    }

    public void SetAlertLevel()
    {
        alertLevel = 1;
        StartCoroutine(alertDuration());
    }

    public void OnEnable()
    {
        PlayerTest.ALERT += SetAlertLevel;
    }
    public void OnDisable()
    {
        PlayerTest.ALERT -= SetAlertLevel;
    }
}
