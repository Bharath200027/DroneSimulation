using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnGrabController : GrabbableEvents
{
    public GameObject dummyRightHand;
    public GameObject dummyLeftHand;

    private bool rightHand, leftHand;
    private void Start()
    {
        rightHand = false;
        leftHand = false;
    }

    public void setRightHand(bool boolean)
    {
        rightHand = boolean;
    }

    public bool getRightHand()
    {
        return rightHand;
    }

    public void setLeftHand(bool boolean)
    {
        leftHand = boolean;
    }

    public bool getLeftHand()
    {
        return leftHand;
    }
    public override void OnGrab(Grabber grabber)
    {
        if (grabber.HandSide == ControllerHand.Right)
        {
            dummyRightHand.SetActive(true);
            //rightHand = true;
        }
         if (grabber.HandSide == ControllerHand.Left)
        {
            dummyLeftHand.SetActive(true);
            //leftHand = false;
        }
    }

    public override void OnRelease()
    {
        if (rightHand == false)
        {
            dummyRightHand.SetActive(false);
        }
        if (leftHand == false)
        {
            dummyLeftHand.SetActive(false);
        }
    }
}
