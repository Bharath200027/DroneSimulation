using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HingeJoint))]
public class SpoolController : MonoBehaviour {

    HingeJoint joint;
    public float speed = 80;

	// Use this for initialization
	void Start () {
        joint = GetComponent<HingeJoint>();
	}
	
	// Update is called once per frame
	void Update () {
        JointMotor motor = joint.motor;
        #region key logic
        //if (Input.GetKey(KeyCode.S)){
        //    motor.targetVelocity = speed;
        //}else if (Input.GetKey(KeyCode.W)){
        //    motor.targetVelocity = -speed;
        //}else{
        //    motor.targetVelocity = 0;
        //}
        //joint.motor = motor;
        #endregion
        if ((InputBridge.Instance.LeftThumbstickAxis.y) > 0.5f)
        {
            motor.targetVelocity = speed;
        }
        else if ((InputBridge.Instance.LeftThumbstickAxis.y) <- 0.5f)
        {
            motor.targetVelocity = -speed;
        }
        else
        {
            motor.targetVelocity = 0;
        }
        joint.motor = motor;

    }
}
