using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Batterysnap : GrabbableEvents
{
    public GameObject SnapObject;
    public GameObject SnapPosition;
    public Grabbable grabpt;
    Grabber grabberHolding;
    public override void OnGrab(Grabber grabber)
    {
        grabberHolding= grabber;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject == SnapObject)
        {
            print("Triggered with the collider");
            grabpt.DropItem(grabberHolding);
            this.transform.position = SnapPosition.transform.position;
            this.transform.rotation = SnapPosition.transform.rotation;
            //grabpt.DropItem(null, true, true);           
            RemoveComponent();
        }
    }

    public void RemoveComponent()
    {
        print("Remove Component");
        gameObject.GetComponent<Grabbable>().enabled = false;
        Destroy(gameObject.GetComponent<Rigidbody>());
    }
}
