using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationMapOnButtonPress : MonoBehaviour
{
    [Header("Object which will rotate based on trigger value")]
    [SerializeField]
    private Transform baseObject;
    [SerializeField]
    private bool xbAxis, ybAxis, zbAxis;
    [SerializeField]
    private bool xInverseMap, yInverseMap, zInverseMap;
    [SerializeField]
    private float minXVal, maxXVal;
    [SerializeField]
    private float minYVal, maxYVal;
    [SerializeField]
    private float minZVal, maxZVal;

    [Space]
    
    [SerializeField]
    private bool isEnabled;

    [SerializeField]
    private Grabbable grabbable;
    private Quaternion lastRotation;

    [SerializeField]
    private ConditionDescription makeConditionTrueOnPressed;



    public void SetEnableStatus(bool b)
    {
        isEnabled = b;
        if (!b)
        {
            baseObject.rotation = lastRotation;
        }
        else
        {
            lastRotation = baseObject.rotation;
        }
    }


    public void LateUpdate()
    {
        if (isEnabled && grabbable.GetPrimaryGrabber())
        {
            if (grabbable.GetPrimaryGrabber().HandSide == ControllerHand.Left)
                MapBasedOnTriggerValue(InputBridge.Instance.LeftTrigger);
            else
                MapBasedOnTriggerValue(InputBridge.Instance.RightTrigger);
        }
    }

    private void MapBasedOnTriggerValue(float val)
    {
        Vector3 rot = baseObject.localEulerAngles;

        if (xbAxis)
        {
            rot.x = xInverseMap ? RangeMappingHelper.Remap(-val, -1, 0, minXVal, maxXVal) : RangeMappingHelper.Remap(val, 0, 1, minXVal, maxXVal);
        }

        if (ybAxis)
        {
            rot.y = yInverseMap ? RangeMappingHelper.Remap(-val, -1, 0, minYVal, maxYVal) : RangeMappingHelper.Remap(val, 0, 1, minYVal, maxYVal);
        }

        if (zbAxis)
        {
            rot.z = zInverseMap ? RangeMappingHelper.Remap(-val, -1, 0, minZVal, maxZVal) : RangeMappingHelper.Remap(val, 0, 1, minZVal, maxZVal);
        }

        baseObject.localEulerAngles = rot;
        if(val > 0.5f)
        {
            StepController.SetConditionValue(makeConditionTrueOnPressed, true);
        }
        else
        {
            StepController.SetConditionValue(makeConditionTrueOnPressed, false);
        }
    }

    
}
