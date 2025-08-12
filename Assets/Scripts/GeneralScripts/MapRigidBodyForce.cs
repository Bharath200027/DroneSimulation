using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapRigidBodyForce : MonoBehaviour
{
    [Header("Base Object For Mapping")]
    [SerializeField]
    private Transform baseObject;
    [SerializeField]
    private bool xbAxis, ybAxis, zbAxis;

    [Space]
    [Header("Object Which will Move based on mapping")]
    [SerializeField]
    private Rigidbody mapObject;
    [SerializeField]
    private bool xmAxis, ymAxis, zmAxis;

    [Space]
    [SerializeField]
    private float multiplier;
    [SerializeField]
    private bool isEnabled;

    private Vector3 lastPos;
    private float distance = 0;

    private void Start()
    {
        lastPos = baseObject.localPosition;
    }
    public void SetEnableStatus(bool b)
    {
        isEnabled = b;
        lastPos = baseObject.localPosition;
    }


    public void LateUpdate()
    {
        if (isEnabled)
        {
            distance = FetchTheDistance();
            MapBasedOnDistance();
        }
    }

    private void MapBasedOnDistance()
    {
        
        if (xmAxis)
        {
            mapObject.AddForce(Vector3.right * distance * multiplier);
        }
        else if (ymAxis)
        {
            mapObject.AddForce(Vector3.up * distance * multiplier);
        }
        else if (zmAxis)
        {
            mapObject.AddForce(Vector3.forward * distance * multiplier);
        }

    }

    private float FetchTheDistance()
    {
        float val = 0;

        if (xbAxis)
        {
            val = lastPos.x - baseObject.localPosition.x;
        }
        else if (ybAxis)
        {
            val = lastPos.y - baseObject.localPosition.y;
        }
        else if (zbAxis)
        {
            val = lastPos.z - baseObject.localPosition.z;
        }

        return val;
    }
}
