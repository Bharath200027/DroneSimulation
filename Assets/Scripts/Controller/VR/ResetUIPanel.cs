using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetUIPanel : MonoBehaviour
{
    [SerializeField]
    private Transform targetTransform;
    [SerializeField]
    private Transform moveTransform;
    
    // Update is called once per frame
    void Update()
    {
        if(InputBridge.Instance.BButtonDown)
        {
            moveTransform.SetPositionAndRotation(targetTransform.position, targetTransform.rotation);
        }
    }
}
