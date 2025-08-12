using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


public class MultiCondtionSetAction : ActionPerformer
{
    [SerializeField]
    private FieldsForMultiConditionAction fieldsForMultiCondition;
    [SerializeField]
    private bool wantToUpdateStep = false;

    public override void PerfromAction()
    { 
        for(int i = 0; i < fieldsForMultiCondition.conditions.Length; i++)
        {
            if(i == 0 && wantToUpdateStep)
            {
                StepController.SetCondition(fieldsForMultiCondition.conditions[i], true);
            }
            else
            {
                StepController.SetCondition(fieldsForMultiCondition.conditions[i], false);
            }
        }
    }

    public void SetValue(FieldsForMultiConditionAction f)
    {
        fieldsForMultiCondition = f;
    }
}
[Serializable]
public class FieldsForMultiConditionAction
{
    [Tooltip("Without Step Updatetion")]
    public Condition[] conditions;
}