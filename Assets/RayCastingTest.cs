using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayCastingTest : MonoBehaviour
{
    public float maxRayDistance = 5;
    RaycastHit hit;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Ray ray = new Ray(transform.position, Vector3.left);
        Debug.DrawLine(transform.position, transform.position + Vector3.left *maxRayDistance, Color.red);
        if (Physics.Raycast(ray, out hit, maxRayDistance))
        {
            Debug.Log("You hit ray");
            Debug.DrawLine(hit.point, hit.point + Vector3.up * 5, Color.green);
        }
    }
}
