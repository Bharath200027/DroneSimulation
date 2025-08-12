using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubmarineDroneFunctionality : MonoBehaviour
{
    Rigidbody rb;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();   
    }
    public void enteredWater()
    {
        //rb.constraints = RigidbodyConstraints.FreezeAll;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = false;
        //rb.isKinematic = true;

        transform.eulerAngles = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
