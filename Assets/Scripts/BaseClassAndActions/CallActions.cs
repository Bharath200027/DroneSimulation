using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Summary:
//     To call multiple different actions on Interaction.
public class CallActions : ActionPerformer
{
    [SerializeField]
    private ActionPerformer[] actions;
    [SerializeField]
    private float delayTime;
    public override void PerfromAction()
    {
        if(delayTime == 0)
        {
            CallBacks();
        }
        else
        {
            StartCoroutine(new DelayHelper().ExecuteDelay(CallBacks, delayTime));
        }
        
    }

    private void CallBacks()
    {
        foreach (ActionPerformer a in actions)
        {
            a.PerfromAction();
        }
    }
}
