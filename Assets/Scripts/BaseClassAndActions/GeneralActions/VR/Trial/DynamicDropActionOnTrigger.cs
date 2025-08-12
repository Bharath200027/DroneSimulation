using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicDropActionOnTrigger : ActionPerformer
{
    [SerializeField]
    private ColliderTriggersAction colliderTriggersAction;

    public override void PerfromAction()
    {
        if(colliderTriggersAction.GetLastValidTriggeredObject())
        {
            Grabbable g = colliderTriggersAction.GetLastValidTriggeredObject().GetComponent<Grabbable>();
            g.DropItem(g.GetPrimaryGrabber());
        }
    }
}
