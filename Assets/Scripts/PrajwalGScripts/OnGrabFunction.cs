using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
public class OnGrabFunction : GrabbableEvents
{

    public GameObject dummyHand;


    public override void OnGrab(Grabber grabber)
    {
        dummyHand.SetActive(true);
    }

    public override void OnRelease()
    {
        dummyHand.SetActive(false);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
