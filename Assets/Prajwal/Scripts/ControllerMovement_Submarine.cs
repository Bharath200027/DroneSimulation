using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;

public class ControllerMovement_Submarine : MonoBehaviour
{
    public Transform leftStick;
    public Transform rightStick;

    public float maxJoystickVerticalAngle = 45f;
    public float maxJoystickHorizontalAngle = 30f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 leftStickPose = InputBridge.Instance.LeftThumbstickAxis;
        Vector2 rightStickPose = InputBridge.Instance.RightThumbstickAxis;
        ConvertVectorToAngles(leftStick, leftStickPose);
        ConvertVectorToAngles(rightStick, rightStickPose);
    }

    public void ConvertVectorToAngles(Transform transform, Vector2 angleFractions)
    {
        transform.localEulerAngles = new Vector3(-Mathf.Lerp(-maxJoystickVerticalAngle, maxJoystickVerticalAngle, ((angleFractions.y + 1) / 2)), 0,0);
        transform.GetChild(0).localEulerAngles = new Vector3(0, 0, Mathf.Lerp(-maxJoystickHorizontalAngle, maxJoystickHorizontalAngle, ((angleFractions.x + 1) / 2)));
        //return returnVector;
    }
}
