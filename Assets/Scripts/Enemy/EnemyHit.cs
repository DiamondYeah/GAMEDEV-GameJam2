using UnityEngine;

public class EnemyHit : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField]
    [Tooltip("Tag the enemy has to collide with for the hit to occur")]
    private string hitTag = "Player";


    private bool caught = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Detects any colliders that enter gameobject's trigger
    private void OnTriggerEnter(Collider other)
    {
        // If haven't been caught yet and collider's tag is equal to hitTag, raise that the player has been caught
        if(!caught && other.gameObject.CompareTag(hitTag))
        {
            caught = true;
            EventManager.RaiseCaughtPlayer();
        }
    }
}
