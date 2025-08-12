using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     To perform different actions on Trigger Interactions.
public class InsectWingSpreadingTriggerAction : MonoBehaviour
{
    
    [SerializeField]
    private string objectItCanTrigger;
    [SerializeField]
    Grabbable grabbable;
    //CUSTOM PART
    public Condition requireCondition;
    public bool isInteracting = false;


    private void Start()
    {
    }

    private void Update()
    {
       
    }

    private void OnTriggerEnter(Collider other)
    {
        bool goAhead = false;
        if (objectItCanTrigger != null && objectItCanTrigger == other.name)
        {
            goAhead = true;
        }
        else
        {
            goAhead = false;
        }

        if(goAhead)
        {
            Grabber g = grabbable.GetPrimaryGrabber();
            grabbable.DropItem(g);
            grabbable.gameObject.SetActive(false);
        }
    }
    private void OnTriggerStay(Collider collision)
    {
        bool goAhead = false;
        if (objectItCanTrigger != null &&  objectItCanTrigger == collision.name)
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

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("On Triggr Exit");
        isInteracting = false;

    }


    public void OnReleaseFun()
    {
        
    }
}
