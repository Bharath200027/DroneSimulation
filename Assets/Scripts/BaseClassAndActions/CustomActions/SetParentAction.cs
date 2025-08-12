using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetParentAction : ActionPerformer
{
    [SerializeField]
    private Transform parentGo;
    [SerializeField]
    private Transform child;
    public float delayTime;

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
    }

    void Helper()
    {
        child.parent = parentGo;
    }
}
