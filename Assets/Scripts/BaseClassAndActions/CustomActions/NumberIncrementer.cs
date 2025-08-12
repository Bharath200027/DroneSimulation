using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberIncrementer : ActionPerformer
{
    public static int number;
    public int targetNumber;
    public Condition requireExecute;
    public Condition toExecute;
    public bool wantToUpdateStep;
    public ActionPerformer[] toPerformActions;
    private float lastTime = 0;


    public override void PerfromAction()
    {
        if (StepController.CheckCondition(requireExecute) && Time.time - lastTime > 1)
        {
            lastTime = Time.time;
            number++;
            if (targetNumber == number)
            {
                StepController.SetCondition(toExecute, wantToUpdateStep);
                foreach (ActionPerformer a in toPerformActions)
                    a.PerfromAction();
            }
            print("Number :: " + number);
        }
       
    }


}
