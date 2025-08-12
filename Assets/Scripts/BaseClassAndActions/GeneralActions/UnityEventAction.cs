using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;


// Summary:
//     To call Multiple Functions on Interaction.
public class UnityEventAction : ActionPerformer
{
    [SerializeField]
    private FieldsForUnityEventAction fieldsForUnityEventAction;
    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(InvokeFunctions, fieldsForUnityEventAction.delayTime));
    }

    private void InvokeFunctions()
    {
        fieldsForUnityEventAction.unityEvent?.Invoke();
        print("IN UNITY ACTION");
    }

    public void SetValue(FieldsForUnityEventAction f)
    {
        fieldsForUnityEventAction = f;
    }
}

[Serializable]
public class FieldsForUnityEventAction
{
    public UnityEvent unityEvent;
    public float delayTime;
}
