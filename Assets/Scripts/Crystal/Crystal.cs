using UnityEngine;

public class Crystal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created]
    private bool isFake = false;
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player") && !isFake)
        {
           EventManager.RaiseCollectedCrystal(); // Only update counter if real
           Destroy(gameObject);
        }            
    }

    public void setFake(bool value)
    {
        isFake = value;
    }
}
