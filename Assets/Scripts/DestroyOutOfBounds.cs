using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBound = 40;
    private float lowerBound = -40;
    private float leftBound = -40;
    private float rightBound = 40;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > topBound || transform.position.z < lowerBound)
        {
            // Just deactivate it
            gameObject.SetActive(false);
        }
        else if (transform.position.x > rightBound || transform.position.x < leftBound)
        {
            // deactivate
            gameObject.SetActive(false);
        }
    }
}
