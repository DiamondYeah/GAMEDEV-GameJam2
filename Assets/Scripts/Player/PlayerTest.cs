using System;
using UnityEngine;

public class PlayerTest : MonoBehaviour
{
    public static Action ALERT;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Manually setting alert");
            ALERT?.Invoke();
        }
    }
}
