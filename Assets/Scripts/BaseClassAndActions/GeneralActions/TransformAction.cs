using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformAction : ActionPerformer
{
    [SerializeField]
    private FieldsForTransformAction[] fieldsForTransformAction = new FieldsForTransformAction[1];
    public float delayTime;

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
    }

    private void Helper()
    {
        foreach(FieldsForTransformAction fc in fieldsForTransformAction)
        {
           
            fc.fromTransform.position = fc.toTransform.position;
            fc.fromTransform.rotation = fc.toTransform.rotation;
            fc.fromTransform = fc.toTransform;
            print("IN TRANSFORM ACTION");

        }
    }

    public void SetValue(FieldsForTransformAction[] obj)
    {
        fieldsForTransformAction = obj;
    }

}

[Serializable]
public class FieldsForTransformAction
{
    public Transform fromTransform;
    public Transform toTransform;
}
