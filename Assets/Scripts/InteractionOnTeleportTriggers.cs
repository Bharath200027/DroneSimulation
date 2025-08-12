using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TeleportAction))]
public class InteractionOnTeleportTriggers : MonoBehaviour
{
    [Header("Require Condition")]
    [SerializeField]
    private Condition _requireCondition;

    [Header("Condition to be change")]
    [SerializeField]
    private Condition _conditionToBeChange;
    

    [SerializeField]
    private ActionPerformer[] actionsToBePerform;
    private TeleportAction teleportAction;
    private void Start()
    {
        teleportAction = GetComponent<TeleportAction>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(StepController.CheckCondition(_requireCondition) && other.tag == "Player")
        {   
            StepController.SetCondition(_conditionToBeChange, true);
            teleportAction.PerfromAction();
            foreach(ActionPerformer a in actionsToBePerform)
            {
                a.PerfromAction();
            }
        }
    }


}
