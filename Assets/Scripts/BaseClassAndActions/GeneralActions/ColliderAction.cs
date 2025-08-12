using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

// Summary:
//     To enable/disable collider on Interaction.
public class ColliderAction : ActionPerformer
{
    [SerializeField]
    private FieldsForColliderAction[] fieldsForColliderAction = new FieldsForColliderAction[1];
    public float delayTime;

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
    }

    private void Helper()
    {
        foreach(FieldsForColliderAction fc in fieldsForColliderAction)
            fc.collider.enabled = fc.isEnabled;
    }

    public void SetValue(FieldsForColliderAction[] obj)
    {
        fieldsForColliderAction = obj;
    }
}

[Serializable]
public class FieldsForColliderAction
{
    public Collider collider;
    public bool isEnabled;
}