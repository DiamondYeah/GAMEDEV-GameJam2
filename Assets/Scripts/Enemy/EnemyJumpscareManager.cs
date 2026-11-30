using System.Collections;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class EnemyJumpscareManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private PlayerController playerController;
    [SerializeField]
    private PlayerLook lookScript;
    [SerializeField]
    private Camera playerCamera;
    [SerializeField]
    private NavMeshAgent enemyAgent;
    [SerializeField]
    private Transform enemyHead;
    [SerializeField]
    private EndScreenUI endScreen;
    [SerializeField]
    private GameObject[] objectsToDisable;

    [Header("Jumpscare Settings")]
    [SerializeField]
    private string losingText = "You Got Caught!";
    [SerializeField]
    private float duration = 1.5f;
    [SerializeField]
    private float turnSpeed = 12f;
    [SerializeField]
    private float faceToCameraDistance = 1.5f;
    [SerializeField]
    private float jumpscareSpeed = 12f;
    [SerializeField]
    private Vector3 jumpscarePosOffset;
    [SerializeField]
    private float yJumpscareOffset = -1f;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.CaughtPlayer += StartJumpscare;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.CaughtPlayer -= StartJumpscare;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Method calls jumpscare coroutine when CaughtPlayer event is called
    private void StartJumpscare()
    {
        StartCoroutine(PerformJumpscare());
    }

    // Method performs coroutine to perform jumpscare animation
    private IEnumerator PerformJumpscare()
    {
        // Disable components and scripts
        playerController.ToggleMovement();
        lookScript.enabled = false;
        playerCamera.GetComponent<CameraController>().enabled = false;
        foreach (GameObject currentObject in objectsToDisable)
        {
            if(currentObject.activeInHierarchy)
            {
                currentObject.SetActive(false);
            }
        }

        // Change settings for enemy agent and rigidbody for jumpscare
        enemyAgent.isStopped = true;
        enemyAgent.enabled = false;
        if (enemyAgent.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = true;
        }

        // Get Transforms of enemy and camera and obtain their distance
        Transform enemyTransform = enemyAgent.transform;
        Transform camTransform = playerCamera.transform;

        // Get target position
        Vector3 target = camTransform.position + jumpscarePosOffset;
        target.y = yJumpscareOffset;

        float count = 0f;
        // Perform jumpscare via while loop
        while (count < duration)
        {
            count += Time.deltaTime;

            // Enemy faces player and jumpscares them
            enemyTransform.position = Vector3.MoveTowards(enemyTransform.position, target, jumpscareSpeed * Time.deltaTime);
            Vector3 lookAtPlayer = camTransform.position - enemyTransform.position;
            lookAtPlayer.y = 0f;
            enemyTransform.rotation = Quaternion.LookRotation(lookAtPlayer);

            // Make camera look towards enemy face
            camTransform.rotation = Quaternion.Slerp(camTransform.rotation, Quaternion.LookRotation(enemyHead.position - camTransform.position), turnSpeed * Time.deltaTime);

            yield return null;
        }

        // Show endscreen
        endScreen.ShowEndScreen(losingText);

        yield return null;
    }
}
