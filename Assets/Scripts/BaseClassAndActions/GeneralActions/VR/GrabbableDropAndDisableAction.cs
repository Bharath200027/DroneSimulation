using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabbableDropAndDisableAction : ActionPerformer
{
    [SerializeField]
    private Grabbable grabbable;
    [SerializeField]
    private bool isEnabled;
    [SerializeField]
    private bool shouldDrop = true;
    public override void PerfromAction()
    {
        grabbable.enabled = isEnabled;

        if(shouldDrop && grabbable.GetPrimaryGrabber())
            grabbable.DropItem(grabbable.GetPrimaryGrabber());
    }

}
