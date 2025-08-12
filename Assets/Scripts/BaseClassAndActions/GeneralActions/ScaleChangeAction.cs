using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleChangeAction : ActionPerformer
{
    [SerializeField]
    private Transform objScaleToBeChage;
    [SerializeField]
    private Vector3 newLocalScale;
    public float delayTime;

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
    }
    
    void Helper()
    {
        objScaleToBeChage.localScale = newLocalScale;
    }
}
