using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class HapticsCustom : GrabbableEvents
{
    public bool HapticsOnGrab = true;
    public float VibrateFrequency = 0.3f;
    public float VibrateAmplitude = 0.1f;
    public float VibrateDuration = 0.1f;
    Grabber currentGrabber;
    // Start is called before the first frame update
    void Start()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.name == "UI Trigger")
        {

            //print("Grabber Name: "+other.transform.parent.parent.parent.parent.parent.parent.parent.parent.parent.Find("Grabber").name);
            currentGrabber = other.transform.parent.parent.parent.parent.parent.parent.parent.parent.parent.Find("Grabber").GetComponent<Grabber>();

            if (HapticsOnGrab&&currentGrabber!=null)
            {
                doHaptics(currentGrabber.HandSide);
            }
        }
    }
    void doHaptics(ControllerHand touchingHand)
    {
        if (input)
        {
            input.VibrateController(VibrateFrequency, VibrateAmplitude, VibrateDuration, touchingHand);
        }
    }
    // Update is called once per frame
    void Update()
    {

    }
}