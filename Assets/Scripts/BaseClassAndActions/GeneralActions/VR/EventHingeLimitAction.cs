using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventHingeLimitAction : ActionPerformer
{
    [SerializeField]
    private EventOnHingeValueChange hingeChange;
    [SerializeField]
    private float triggerValue;
    [SerializeField]
    private float delayTime;

    public override void PerfromAction()
    {
        if (delayTime != 0)
        {
            StartCoroutine(new DelayHelper().ExecuteDelay(ChangeHinge, delayTime));
        }
        else
        {
            ChangeHinge();
        }
        
    }

    private void ChangeHinge()
    {
        hingeChange.triggerValue = triggerValue;
    }
}
