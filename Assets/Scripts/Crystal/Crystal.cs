using UnityEngine;

public class Crystal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created]
    private bool isFake = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player") && !isFake)
        {
           Destroy(gameObject);
           Debug.Log("Real Crystal");
           EventManager.RaiseCollectedCrystal(); // Only update counter if real
        }

        //Add fake crystal logic
        else if(other.CompareTag("Player") && isFake)
        {
           Destroy(gameObject);
           Debug.Log("Fake Crystal!!");
        }
            
    }

    public void setFake(bool value)
    {
        isFake = value;
    }
}
