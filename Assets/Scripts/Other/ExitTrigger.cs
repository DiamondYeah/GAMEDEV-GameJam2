using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject exitDoor;
    [SerializeField]
    private EndScreenUI endScreen;


    [Header("Settings")]
    [SerializeField]
    [Tooltip("Message displayed on end screen when the player reaches the gate")]
    private string winMessage = "You escaped!";

    // Prevents the end screen from being triggered more than once
    private bool hasTriggered = false;


    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.CollectedAllCrystals += DisableDoor;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.CollectedAllCrystals -= DisableDoor;
    }


    private void DisableDoor()
    {

        if (exitDoor.gameObject.activeInHierarchy)
        {
            exitDoor.SetActive(false);
        }
    }

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Do nothing if end screen has been triggered or player did not trigger it
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;
        endScreen.ShowEndScreen(winMessage);
    }
}

