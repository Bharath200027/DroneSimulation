using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     To perform different actions on Trigger Interactions.
public class CustomColliderTriggerAction : MonoBehaviour
{
    
    [SerializeField]
    private string objectItCanTrigger;
    [Tooltip("String you entered in above field is GameObject TAG or NAME")]
    [SerializeField]
    private bool isTag = false;

    //CUSTOM PART
    public Transform insectParent;
    public Condition requireCondition;
    private bool isInsectPicked;
    private GameObject pickedObject;
    private GameObject lastPickedObject;
    [SerializeField]
    private ActionPerformer onPressActions;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("CUSTOM On Trigger Entered Collider Name : " + other.name);

        if (!StepController.CheckCondition(requireCondition))
            return;

        bool goAhead = false;

        if (objectItCanTrigger == null)
        {
            goAhead = true;
        }
        else
        {
            goAhead = false;
        }

        if (goAhead)
        {
            
        }

    }

    private void OnTriggerStay(Collider other)
    {
        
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

        if (goAhead && StepController.CheckCondition(requireCondition) && !isInsectPicked)
        {
            //CUSTOMPART
            isInsectPicked = true;
            pickedObject = other.gameObject;
            pickedObject.transform.parent = transform;
            pickedObject.GetComponent<Rigidbody>().useGravity = false;
            pickedObject.GetComponent<Rigidbody>().isKinematic = true;
            pickedObject.GetComponent<BoxCollider>().enabled = false;
            onPressActions.PerfromAction();

        }

        if (goAhead && !StepController.CheckCondition(requireCondition))
        {
            //CUSTOMPART
            isInsectPicked = false;
            if (pickedObject == null)
                return;
            pickedObject.transform.parent = insectParent;
            pickedObject.GetComponent<Rigidbody>().useGravity = true;
            pickedObject.GetComponent<Rigidbody>().isKinematic = false;
            pickedObject.GetComponent<BoxCollider>().enabled = true;
            pickedObject = null;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("On Triggr Exit");
        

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

    }


    public void OnReleaseFun()
    {
        if(pickedObject)
        {
            pickedObject.transform.parent = insectParent;
            pickedObject.GetComponent<Rigidbody>().useGravity = true;
            pickedObject.GetComponent<Rigidbody>().isKinematic = false;
            pickedObject.GetComponent<BoxCollider>().enabled = true;
        }
    }
}
