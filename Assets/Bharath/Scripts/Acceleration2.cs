using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Acceleration2 : MonoBehaviour
{
    private Rigidbody rb;
    public Transform droneBody;
    public GameObject drone;
    [SerializeField] GameObject[] propeller;
    public float moveSpeed = 0.05f;
    public float rotateSpeed = 1f;
    public float tiltSpeed = 1f;
    public float tiltAngle = 45f;
    public float turnSpeed = 1f;
    public float stabilization;
    float horizontalInput, verticalInput, upDownInput, lefRightInput;
    public float pitch, yaw, roll;
    public float maxRotX = 90;
    public float maxRotZ = 90;
    private float rotAroundX = 0f;
    private float rotAroundZ = 0f;
    

    public float maxSpeed = 5f; // Maximum speed of the drone
    public float acceleration = 1f; // Rate of speed increase
    public Vector3 inputVector; // Input from your control system (e.g., joystick, keyboard)

    private Rigidbody droneRigidbody;
    private float currentSpeed = 0f;
    private float drone_yaw;
    private float drone_pitch;
    private float drone_roll;
   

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
        drone_pitch = 0f;
        

        if (Input.GetKey(KeyCode.A)) horizontalInput = -1f;
        if (Input.GetKey(KeyCode.D)) horizontalInput = 1f;
        if (Input.GetKey(KeyCode.R)) drone_pitch = 1f;
        if (Input.GetKey(KeyCode.F)) drone_pitch = -1f;
        if (Input.GetKey(KeyCode.G)) drone_roll = 1f;
        if (Input.GetKey(KeyCode.H)) drone_roll = -1f;
        if (Input.GetKey(KeyCode.S)) verticalInput = -1f;
        if (Input.GetKey(KeyCode.W)) verticalInput = 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) lefRightInput = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) lefRightInput = 1f;
        if (Input.GetKey(KeyCode.UpArrow)) upDownInput = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) upDownInput = -1f;


        //TiltDrone();
        Movement();
        TurnDrone();
        StopDrone();
        Propellor();
    }


    void TiltDrone()
    {
        Quaternion targetRotation = Quaternion.Euler(tiltAngle * verticalInput, 0f, tiltAngle * -horizontalInput);
        droneBody.transform.localRotation = Quaternion.Lerp(droneBody.transform.localRotation, targetRotation, tiltSpeed * Time.deltaTime);
    }

    public void TileDrone()
    {
        if (InputBridge.Instance.XButtonDown && Input.GetKey(KeyCode.T))
        {
            float tiltAroundX = Input.GetAxis("Vertical") * tiltAngle;
            // Rotate the cube by converting the angles into a quaternion.
            Quaternion target = Quaternion.Euler(tiltAroundX, 0, 0);

            Debug.Log("The target values are" + target);
            // Dampen towards the target rotation
            transform.rotation = Quaternion.Slerp(droneBody.transform.localRotation, target, Time.deltaTime * tiltSpeed);
        }
        else if (InputBridge.Instance.YButtonDown && Input.GetKey(KeyCode.G))
        {
            float tiltAroundX = Input.GetAxis("Vertical") * tiltAngle;
            // Rotate the cube by converting the angles into a quaternion.
            Quaternion target = Quaternion.Euler(tiltAroundX * -1, 0, 0);
            Debug.Log("The target values are" + target);
            // Dampen towards the target rotation
            transform.rotation = Quaternion.Slerp(droneBody.transform.rotation, target, Time.deltaTime * tiltSpeed);
        }
    }

    public void TurnDrone()
    {
        Pitch();
        Roll();
        //droneBody.Rotate(drone_pitch, 0, drone_roll);
       // rb.MoveRotation(Quaternion.Slerp(rb.rotation, Quaternion.Euler(new Vector3(rb.rotation.eulerAngles.x, 0, rb.rotation.eulerAngles.z)), stabilization));
    }

    public void StopDrone()
    {
        if (Input.GetKey(KeyCode.M))
        {
            transform.position += droneBody.transform.position * -0.1f * Time.deltaTime;
            maxSpeed = 0;
            acceleration = 0;
            moveSpeed = 0;
            rotateSpeed = 0;
            tiltSpeed = 0;
            tiltAngle = 0;
            turnSpeed = 0;
            transform.rotation = new Quaternion(0, 0, 0, 1);
            PropellorStop();

        }
        else
        {
            return;
        }
    }

    public void Lights()
    {
        drone.transform.GetChild(0).GetChild(0).GetChild(0).GetChild(2).GetChild(21).gameObject.GetComponent<Light>().enabled = true;
    }



    #region Propellor Function


    public void Propellor()
    {
        PropellorStart();
        PropellorStop();
    }
    public void PropellorStart()
    {
        if (Input.GetKey(KeyCode.L))
        {
            foreach (GameObject i in propeller)
            {
                i.gameObject.SetActive(true);
                Debug.Log("The propellor is not active");
            }
        }

    }
    public void PropellorStop()
    {
        if (Input.GetKey(KeyCode.K))
        {
            foreach (GameObject i in propeller)
            {
                i.gameObject.SetActive(false);
                Debug.Log("The propellor is not active");
            }
        }
    }
    #endregion



    public void Pitch()
    {
        if (Input.GetKey(KeyCode.R))
        {
            rotAroundX += turnSpeed * Time.deltaTime;
            rotAroundX = Mathf.Clamp(rotAroundX, -45, 45);
            var rot = transform.localEulerAngles;
            rot.x = rotAroundX;
            transform.localEulerAngles = rot;
        }
        else if (Input.GetKey(KeyCode.F))
        {
            rotAroundX -= turnSpeed * Time.deltaTime;
            rotAroundX = Mathf.Clamp(rotAroundX, -45, 45);
            var rot = transform.localEulerAngles;
            rot.x = rotAroundX;
            transform.localEulerAngles = rot;
        }
    }

    public void Roll()
    {
        if (Input.GetKey(KeyCode.G))
        {
            rotAroundZ += turnSpeed * Time.deltaTime;
            rotAroundZ = Mathf.Clamp(rotAroundZ, -90, 90);
            var rot = transform.localEulerAngles;
            rot.z = rotAroundZ;
            transform.localEulerAngles = rot;
        }

    
        else if (Input.GetKey(KeyCode.H))
        {
            rotAroundZ -= turnSpeed * Time.deltaTime;
            rotAroundZ = Mathf.Clamp(rotAroundZ, -90, 90);
            var rot = transform.localEulerAngles;
            rot.z = rotAroundZ;
            transform.localEulerAngles = rot;
        }
    }

    void Movement()
    {
        // Calculate the movement vector based on the input axes
        Vector3 movement = new Vector3(horizontalInput, upDownInput, verticalInput);

        // Normalize the movement vector t
        // o maintain consistent speed regardless of direction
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
