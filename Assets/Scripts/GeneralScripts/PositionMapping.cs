using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionMapping : MonoBehaviour
{
    [Header("Base Object For Mapping")]
    [SerializeField]
    private Transform baseObject;
    [SerializeField]
    private bool xbAxis, ybAxis, zbAxis;

    [Space]
    [Header("Object Which will Move based on mapping")]
    [SerializeField]
    private Transform mapObject;
    [SerializeField]
    private bool xmAxis, ymAxis, zmAxis;

    [Space]
    [SerializeField]
    private float multiplier;
    [SerializeField]
    private bool isEnabled;

    private Vector3 lastPos;
    private float distance = 0;

    public void SetMultiplier(float f)
    {
        multiplier = f;
    }
    public void SetEnableStatus(bool b)
    {
        isEnabled = b;
        lastPos = baseObject.localPosition;
    }


    public void LateUpdate()
    {
        if(isEnabled)
        {
            distance = FetchTheDistance();
            MapBasedOnDistance();
        }
    }

    private void MapBasedOnDistance()
    {
        Vector3 pos = mapObject.localPosition;
        if (xmAxis)
        {
            pos.x += distance * multiplier;
        }
        else if (ymAxis)
        {
            pos.y += distance * multiplier;
        }
        else if (zmAxis)
        {
            pos.z += distance * multiplier;
        }

        mapObject.localPosition = pos;
    }

    private float FetchTheDistance()
    {
        float val = 0;

        if(xbAxis)
        {
            val = lastPos.x - baseObject.localPosition.x;
        }
        else if(ybAxis)
        {
            val = lastPos.y - baseObject.localPosition.y;
        }
        else if(zbAxis)
        {
            val = lastPos.z - baseObject.localPosition.z;
        }

        lastPos = baseObject.localPosition;
        return val;
    }
}
