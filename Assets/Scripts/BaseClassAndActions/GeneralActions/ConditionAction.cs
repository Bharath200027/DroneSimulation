using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Summary:
//     To change the condition statisfied status on Interaction.

public class ConditionAction : ActionPerformer
{
    [SerializeField]
    private Condition condition;
    [SerializeField]
    private bool updateStepNumber;
    [SerializeField]
    private int key = -1;
    public float delayTime;

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
        
    }
    public void Helper()
    {
        Debug.Log("DEBUG : IN CONDTION ACTION");
        StepController.SetCondition(condition, updateStepNumber, key);
    }
}
