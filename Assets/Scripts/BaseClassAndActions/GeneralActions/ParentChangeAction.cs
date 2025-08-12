using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParentChangeAction : ActionPerformer
{
    [SerializeField]
    private Transform toBeChild;
    [SerializeField]
    private Transform toBeParent;
    public float delayTime;

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(() => toBeChild.parent = toBeParent, delayTime));
    }
}
