using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ActionOnAngleChange : MonoBehaviour
{
    [SerializeField]
    private Transform rotationObject;
    [Space]
    [Header("Option Fields : Add Value for Any on Field")]
    
    [SerializeField]
    private Vector3 rotationToTrigger;
    [SerializeField]
    private Transform rotationObjectToTrigger;
    [SerializeField]
    [Space]
    [Space]
    private UnityEvent triggerEvent;
    [SerializeField]
    private bool isLocalAngle;
    [SerializeField]
    private bool isFunctionRunning;

    private  float lastCallTime = -2;

    private void FixedUpdate()
    {
        if(isFunctionRunning && Time.time - lastCallTime > 2f)
        {
            lastCallTime = Time.time;
            if(rotationObjectToTrigger != null)
            {
                if(rotationObject.rotation == rotationObjectToTrigger.rotation)
                    triggerEvent?.Invoke();
            }
            else
            {
                if (isLocalAngle && rotationObject.localRotation.eulerAngles == rotationToTrigger)
                {
                    triggerEvent?.Invoke();
                }
                else if (rotationObject.rotation.eulerAngles == rotationToTrigger)
                {
                    triggerEvent?.Invoke();
                }
            }
           
        }
    }

    public void ChangeStatus(bool val)
    {
        isFunctionRunning = val;
    }



}
