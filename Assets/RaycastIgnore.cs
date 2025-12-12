using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastIgnore : MonoBehaviour
{
    public float maxRayDistance = 5;
    public LayerMask activeLayers;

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
        RaycastHit[] hits = Physics.RaycastAll(ray, maxRayDistance, activeLayers);
        Debug.DrawLine(transform.position, transform.position + Vector3.left * maxRayDistance, Color.red);
        //if (Physics.Raycast(ray, out hit, maxRayDistance))
        foreach (RaycastHit hit in hits)
        {
            Debug.Log("You hit ray");
            Debug.DrawLine(hit.point, hit.point + Vector3.up * 5, Color.green);
        }
    }
}
