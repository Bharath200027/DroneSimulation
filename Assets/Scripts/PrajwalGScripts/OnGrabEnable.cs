using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
public class OnGrabEnable : GrabbableEvents
{
   public int grab_count;

    public GameObject righHandModel, leftHandModel;
    public bool rightGrabbed, leftGrabbed;
    Grabber currentGrabber;
    // Start is called before the first frame update
    void Start()
    {
        
    }
   
    // Update is called once per frame
    void Update()
    {
        //if(!InputBridge.Instance.LeftGripDown&& leftGrabbed)
        //{
        //    leftGrabbed = false;
        //    leftHandModel.SetActive(false);
        //}
        //else if (!InputBridge.Instance.RightGripDown && rightGrabbed)
        //{
        //    righHandModel.SetActive(false);
        //    rightGrabbed = false;
        //}
    }

    public override void OnGrab(Grabber grabber)
    {
        //if (grab_count >= 2)
        //{
        //    grab_count = 0;
        //}

        //grab_count++;
/////////////////////////////////////////////////////////////   
        //if(grabber.HandSide== ControllerHand.Right)
        //{
        //    righHandModel.SetActive(true);
        //    rightGrabbed = true;
        //}
        //else if (grabber.HandSide == ControllerHand.Left)
        //{
        //    leftHandModel.SetActive(true);
        //    leftGrabbed = true;
        //}
    }

   

    public override void OnNoLongerClosestGrabbable(ControllerHand touchingHand)
    {
        //if(rightGrabbed||leftGrabbed)
        //{
        //    if (rightGrabbed && touchingHand==ControllerHand.Right)
        //    {
        //        rightGrabbed = false;
        //        righHandModel.SetActive(false);
        //    }
        //    else if(leftGrabbed && touchingHand==ControllerHand.Left)
        //    {
        //        leftGrabbed = false;
        //        leftHandModel.SetActive(false);
        //    }
        //    print(" hand name:" + touchingHand);
        //}


    }
    public override void OnNoLongerClosestRemoteGrabbable(ControllerHand touchingHand)
    {
        print(" hand name:" + touchingHand);
    }
    public override void OnRelease()
    {
        Grabbable grabbable = GetComponent<Grabbable>();
        //leftHandModel.SetActive(false);
        //righHandModel.SetActive(false);
        //List<Grabber> grabbers = new List<Grabber>();
        //if( grabbable.HeldByGrabbers.Count==1)
        // {

        //     print("releasing :" + grabbable.HeldByGrabbers[0]);
        //     if(grabbable.HeldByGrabbers[0].HandSide==ControllerHand.Right)
        //     {
        //        if(leftHandModel.activeSelf==true)
        //         {
        //             leftGrabbed = false;
        //             leftHandModel.SetActive(false);
        //         }
        //     }
        //     else if (grabbable.HeldByGrabbers[0].HandSide == ControllerHand.Left)
        //     {
        //         if (righHandModel.activeSelf == true)
        //         {
        //             rightGrabbed = false;
        //             righHandModel.SetActive(false);
        //         }
        //     }
        // }
        //else if (grabbable.HeldByGrabbers.Count == 0)
        // {
        //     if(rightGrabbed)
        //     {
        //         rightGrabbed = false;
        //         righHandModel.SetActive(false);
        //     }
        //     else if(leftGrabbed)
        //     {
        //         leftGrabbed = false;
        //         leftHandModel.SetActive(false);
        //     }
        // }
        //print("released Controller"+grabbable.GetClosestGrabber().HandSide);
    }

}
