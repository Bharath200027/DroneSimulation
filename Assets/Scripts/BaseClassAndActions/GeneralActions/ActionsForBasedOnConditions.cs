using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     To call different action based-on different condition status on Interaction.
public class ActionsForBasedOnConditions : ActionPerformer
{

    [SerializeField]
    private CondtionsWithRespActions[] conditionAndActions;

    public override void PerfromAction()
    {
       for(int i = 0; i < conditionAndActions.Length; i++)
       {
            if (CheckRequireCondition(conditionAndActions[i].requireConditionsForAction))
            {
                foreach (ActionPerformer a in conditionAndActions[i].actionForCalls)
                {
                    a.PerfromAction();
                }
            }
        }
    }

    private bool CheckRequireCondition(Condition[] requireConditions)
    {
        bool ans = true;

        foreach(Condition c in requireConditions)
        {
            ans = ans && StepController.CheckCondition(c);
            
            if (!ans)
                break;
        }

        return ans;
    }
}

[Serializable]
public class CondtionsWithRespActions
{
    public Condition[] requireConditionsForAction;
    public ActionPerformer[] actionForCalls;
}