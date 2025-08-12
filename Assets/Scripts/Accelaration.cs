using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Accelaration : MonoBehaviour
{
    public Transform droneBody;
    public float moveSpeed = 1f;
    public float rotateSpeed = 1f;
    public float tiltSpeed = 1f;
    public float tiltAngle = 45f;
    float horizontalInput, verticalInput, upDownInput, lefRightInput;

    public float maxSpeed = 10f; // Maximum speed of the drone
    public float acceleration = 2f; // Rate of speed increase
    public Vector3 inputVector; // Input from your control system (e.g., joystick, keyboard)

    private Rigidbody droneRigidbody;
    private float currentSpeed = 0f;

    private void Start()
    {
        droneRigidbody = GetComponent<Rigidbody>();
    }
    void Update()
    {
        horizontalInput = 0f;
        verticalInput = 0f;
        lefRightInput = 0f;
        upDownInput = 0f;

        if (Input.GetKey(KeyCode.A)) horizontalInput = -1f;
        if (Input.GetKey(KeyCode.D)) horizontalInput = 1f;
        if (Input.GetKey(KeyCode.S)) verticalInput = -1f;
        if (Input.GetKey(KeyCode.W)) verticalInput = 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) lefRightInput = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) lefRightInput = 1f;
        if (Input.GetKey(KeyCode.UpArrow)) upDownInput = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) upDownInput = -1f;



        //horizontalInput = InputBridge.Instance.RightThumbstickAxis.x;
        //verticalInput = InputBridge.Instance.RightThumbstickAxis.y;
        //if (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.x) >= 0.5f)
        //{
        //    lefRightInput = InputBridge.Instance.LeftThumbstickAxis.x;
        //}
        //if (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.y) >= 0.5f)
        //{
        //    upDownInput = InputBridge.Instance.LeftThumbstickAxis.y;
        //}

        TiltDrone();
        Movement();
    }
    void TiltDrone()
    {
        Quaternion targetRotation = Quaternion.Euler(tiltAngle * verticalInput, 0f, tiltAngle * -horizontalInput);
        droneBody.transform.localRotation = Quaternion.Lerp(droneBody.transform.localRotation, targetRotation, tiltSpeed * Time.deltaTime);
    }
    void Movement()
    {
        // Calculate the movement vector based on the input axes
        Vector3 movement = new Vector3(horizontalInput, upDownInput, verticalInput);

        // Normalize the movement vector to maintain consistent speed regardless of direction
        movement = movement.normalized;

        //Move the object by translating its position
        //transform.Translate(movement);

        // Calculate the new speed based on acceleration
        currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);

        Vector3 speedmovement = movement * currentSpeed * Time.deltaTime; 
        droneRigidbody.MovePosition(transform.position + speedmovement);

        // Calculate the rotation amount based on the input axis and speed
        float rotationAmount = lefRightInput * rotateSpeed * Time.deltaTime;

        // Rotate the object around its up axis
        transform.Rotate(transform.rotation.x, rotationAmount, transform.rotation.z);
    }
}
