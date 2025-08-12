using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     To perform different actions on Trigger Interactions.
public class ColliderTriggersAction : MonoBehaviour
{
    [SerializeField]
    private bool wantToUseRequireCondition = false;
    [Space]
    [SerializeField]
    private Condition requireCondition;
    [Space(50)]


    [SerializeField]
    private ActionPerformer[] actionsForOnTriggerEnter;
    [SerializeField]
    private ActionPerformer[] actionsForOnTriggerStay;
    [SerializeField]
    private ActionPerformer[] actionsForOnTriggerExit;
    
    [SerializeField]
    private string objectItCanTrigger;
    [Tooltip("String you entered in above field is GameObject TAG or NAME")]
    [SerializeField]
    private bool isTag = false;
    [SerializeField]
    private bool disableObjOnTrigger = false;
    private GameObject lastValidCollisionObject;

    private bool enterActionAvailable, stayActionAvailable, exitActionAvailable;


    private void Start()
    {
        enterActionAvailable = actionsForOnTriggerEnter.Length > 0 ? true : false;
        stayActionAvailable = actionsForOnTriggerStay.Length > 0 ? true : false;
        exitActionAvailable = actionsForOnTriggerExit.Length > 0 ? true : false;

    }
    private void OnTriggerEnter(Collider other)
    {
        
        if (!enterActionAvailable)
        {
            return;
        }

        Debug.Log("On Trigger Entered ObjectCollide:" + objectItCanTrigger);
        Debug.Log("On Trigger Entered isTag:" + isTag);
        Debug.Log("On Trigger Entered tag compare:" + objectItCanTrigger == other.tag);
        Debug.Log("On Trigger Entered Collider Name : " + other.name);
        bool goAhead = false;

        if(objectItCanTrigger == null)
        {
            goAhead = true;
        }
        else if(objectItCanTrigger != null && isTag && objectItCanTrigger == other.tag)
        {
            Debug.Log("On Trigger Entered 1" + enterActionAvailable);
            goAhead = true;
        }
        else if (objectItCanTrigger != null && !isTag && objectItCanTrigger == other.name)
        {
            Debug.Log("On Trigger Entered 2" + enterActionAvailable);
            goAhead = true;
        }
        else
        {
            goAhead = false;
        }
        
        if(goAhead && wantToUseRequireCondition)
        {
            goAhead = StepController.CheckCondition(requireCondition);
        }

        if (goAhead)
        {
            lastValidCollisionObject = other.gameObject;
            
            Debug.Log("On Trigger Entered Go Ahead " + enterActionAvailable);
            foreach (ActionPerformer a in actionsForOnTriggerEnter)
            {
                Debug.Log("On Trigger Entered Perform");
                a.PerfromAction();
            }
            if (disableObjOnTrigger)
                DisbaleGameObjectOnTriggerEnter();
        }
       
    }

    private void OnTriggerStay(Collider other)
    {
        if (!stayActionAvailable)
        {
            return;
        }
        bool goAhead = false;

        if (objectItCanTrigger == null)
        {
            goAhead = true;
        }
        else if (objectItCanTrigger != null && isTag && objectItCanTrigger == other.tag)
        {
            goAhead = true;
        }
        else if (objectItCanTrigger != null && !isTag && objectItCanTrigger == other.name)
        {
            goAhead = true;
        }
        else
        {
            goAhead = false;
        }

        if (goAhead && wantToUseRequireCondition)
        {
            goAhead = StepController.CheckCondition(requireCondition);
        }

        if (goAhead)
        {
            lastValidCollisionObject = other.gameObject;
            foreach (ActionPerformer a in actionsForOnTriggerStay)
            {
                a.PerfromAction();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("On Triggr Exit");
        if (!exitActionAvailable)
            return;

        bool goAhead = false;

        if (objectItCanTrigger == null)
        {
            goAhead = true;
        }
        else if (objectItCanTrigger != null && isTag && objectItCanTrigger == other.tag)
        {
            goAhead = true;
        }
        else if (objectItCanTrigger != null && !isTag && objectItCanTrigger == other.name)
        {
            goAhead = true;
        }
        else
        {
            goAhead = false;
        }

        if (goAhead && wantToUseRequireCondition)
        {
            goAhead = StepController.CheckCondition(requireCondition);
        }

        if (goAhead)
        {
            lastValidCollisionObject = null;
            foreach (ActionPerformer a in actionsForOnTriggerExit)
            {
                a.PerfromAction();
            }
        }
    }

    public GameObject GetLastValidTriggeredObject()
    {
        return lastValidCollisionObject;
    }

    public void DisbaleGameObjectOnTriggerEnter()
    {
        lastValidCollisionObject.SetActive(false);
    }
}



