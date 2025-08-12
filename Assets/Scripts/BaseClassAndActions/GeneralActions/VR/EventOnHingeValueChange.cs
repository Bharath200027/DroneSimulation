using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EventOnHingeValueChange : MonoBehaviour
{
    [SerializeField]
    private UnityEvent OnValueChange;
    [SerializeField]
    private HingeJoint objectToRotation;
    [SerializeField]
    public float triggerValue;
    public static float lastCallTime = -2;

    private void FixedUpdate()
    {
        if (Mathf.Abs(objectToRotation.angle - triggerValue) <= 5 && Time.time - lastCallTime > 2f)
        {
            lastCallTime = Time.time;
            OnValueChange?.Invoke();
        }
    }
}
