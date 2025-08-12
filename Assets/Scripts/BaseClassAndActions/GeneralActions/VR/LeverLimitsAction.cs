using BNG;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LeverLimitsAction : ActionPerformer
{

    [SerializeField]
    private Lever lever;
    [SerializeField]
    private float delayTime;
    [SerializeField]
    private bool forLeverUp;

    public override void PerfromAction()
    {
        if (delayTime != 0)
        {
            StartCoroutine(new DelayHelper().ExecuteDelay(ValueChange,delayTime));
        }
        else
        {
            ValueChange();
        }
        
    }

    private void ValueChange()
    {
        if(!forLeverUp)
        {
            UnityEvent e = lever.onLeverUp;
            lever.onLeverDown = e;
            lever.onLeverUp = null;
        }
        
        else
        {
            UnityEvent e = lever.onLeverDown;
            lever.onLeverDown = null;
            lever.onLeverUp = e;
        }
    }
}
