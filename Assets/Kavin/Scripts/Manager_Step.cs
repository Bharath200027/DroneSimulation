using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using BNG;

public class Manager_Step : MonoBehaviour
{

    public Transform droneBody;
    public Transform droneparent;

    [SerializeField]
    private ProgessTracker progressTracker;
    public bool Keypressed;
    public List<string> Leftinstructions;
    [SerializeField]
    private List<string> Rightinstructions;

    [SerializeField]
    private TextMeshProUGUI Serialnumber;
    public TextMeshProUGUI textvalue;

    public int LeftStepCount;
    public int RightStepCount;

    public bool verticalup;
    public bool verticaldown;
    public bool horizontalup;
    public bool horizontaldown; 
    public bool leftrightup;
    public bool leftrightdown;
    public bool upbool;
    public bool downbool;

    public float moveSpeed = 1f;
    public float rotateSpeed = 1f;
    public float tiltSpeed = 1f;
    public float tiltAngle = 10f;
    float horizontalInput, verticalInput, upDownInput, lefRightInput;


    public GameObject EnableDroneBtn;

    public DroneSimulator droneSimulator;
    // Start is called before the first frame update
    void Start()
    {
        progressTracker.NotifyInstructor();
        LeftStepCount = 0;
        RightStepCount = 0;
        // textvalue.text = Leftinstructions[LeftStepCount];
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = 0f;
        verticalInput = 0f;
        lefRightInput = 0f;
        upDownInput = 0f;

        if (progressTracker.currentPhase == ProgessTracker.Phase.LeftAxis&& droneSimulator.GetHeldController())
        {
            if((InputBridge.Instance.LeftThumbstickAxis.y) >= 0.75f)  // write the if value here
            {
                if (LeftStepCount == 0)
                {
                    upbool = true;
                    LeftStepsFlow(LeftStepCount);
                }
            }
            if ((InputBridge.Instance.LeftThumbstickAxis.y) <= 0.3f && (InputBridge.Instance.LeftThumbstickAxis.y) == 0f)
            {
                upbool = false;
            }


            if ((InputBridge.Instance.LeftThumbstickAxis.y) <= -0.75f)
            {
                if (LeftStepCount == 1)
                {
                    downbool = true;
                    LeftStepsFlow(LeftStepCount);
                }

            }
            if ((InputBridge.Instance.LeftThumbstickAxis.y) >= -0.3f && (InputBridge.Instance.LeftThumbstickAxis.y) == 0f)
            {
                downbool = false;
            }


            if ((InputBridge.Instance.LeftThumbstickAxis.x) <= -0.75f)
            {
                if (LeftStepCount == 2)
                {
                    leftrightdown = true;
                    LeftStepsFlow(LeftStepCount);
                }

            }
            if ((InputBridge.Instance.LeftThumbstickAxis.x) >= -0.3f && (InputBridge.Instance.LeftThumbstickAxis.x) == 0f)
            {
                leftrightdown = false;
            }


            if ((InputBridge.Instance.LeftThumbstickAxis.x) >= 0.75f)  // write the if value here
            {
                if (LeftStepCount == 3)
                {
                    leftrightup = true;
                    LeftStepsFlow(LeftStepCount);
                }
            }
            if ((InputBridge.Instance.LeftThumbstickAxis.x) <= 0.3f && (InputBridge.Instance.LeftThumbstickAxis.x) == 0f)
            {
                leftrightup = false;
            }


        }

        if ((InputBridge.Instance.LeftThumbstickAxis.y) >= 0.5f && upbool)
        {
            upDownInput =1f;
        }
        if ((InputBridge.Instance.LeftThumbstickAxis.y) <= -0.5f && downbool)
        {
            upDownInput = -1f;
        }
        if ((InputBridge.Instance.LeftThumbstickAxis.x) <= -0.5f && leftrightdown)
        {
            lefRightInput = -1f;
        }
        if ((InputBridge.Instance.LeftThumbstickAxis.x) >= 0.5f && leftrightup)
        {
            lefRightInput = 1f;
        }

        if (progressTracker.currentPhase == ProgessTracker.Phase.RightAxis&& droneSimulator.GetHeldController())
        {
            if ((InputBridge.Instance.RightThumbstickAxis.y) >= 0.75f)  // write the if value here
            {
                print("Input");
                if (RightStepCount == 0)
                {
                    verticalup = true;
                    RightStepsFlow(RightStepCount);
                }
            }
            if ((InputBridge.Instance.RightThumbstickAxis.y) <= 0.3f && (InputBridge.Instance.RightThumbstickAxis.y) == 0f)
            {
                verticalup = false;
            }

            if ((InputBridge.Instance.RightThumbstickAxis.y) <= -0.75f)
            {
                if (RightStepCount == 1)
                {
                    verticaldown = true;
                    RightStepsFlow(RightStepCount);
                }

            }
            if ((InputBridge.Instance.RightThumbstickAxis.y) >= -0.3f && (InputBridge.Instance.RightThumbstickAxis.y) == 0f)
            {
                verticaldown = false;
            }

            if ((InputBridge.Instance.RightThumbstickAxis.x) <= -0.75f)
            {
                if (RightStepCount == 2)
                {
                    horizontaldown = true;
                    RightStepsFlow(RightStepCount);
                }
            }
            if ((InputBridge.Instance.RightThumbstickAxis.x) >= -0.3f && (InputBridge.Instance.RightThumbstickAxis.x) <= 0f)
            {
                horizontaldown = false;
            }

            if ((InputBridge.Instance.RightThumbstickAxis.x) >= 0.75f)
            {
                if (RightStepCount == 3)
                {
                    horizontalup = true;
                    RightStepsFlow(RightStepCount);
                }
            }
            if ((InputBridge.Instance.RightThumbstickAxis.x) <= 0.3f && (InputBridge.Instance.RightThumbstickAxis.x) >= 0f)
            {
                horizontalup = false;
            }
        }


        if ((InputBridge.Instance.RightThumbstickAxis.y) >= 0.5f && verticalup)
        {
            print("Vertical Input");
            verticalInput = 1f;
        }
        if ((InputBridge.Instance.RightThumbstickAxis.y) <= -0.5f && verticaldown)
        {
            verticalInput = -1f;
        }
        if ((InputBridge.Instance.RightThumbstickAxis.x) <= -0.5f && horizontaldown)
        {
            horizontalInput = -1f;
        }
        if ((InputBridge.Instance.RightThumbstickAxis.x) >= 0.5f && horizontalup)
        {
            horizontalInput = 1f;
        }


        if (droneSimulator.GetHeldController())
        {
            TiltDrone();
            Movement();
        }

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
        movement = movement.normalized * moveSpeed * Time.deltaTime;

        // Move the object by translating its position
        droneparent.transform.Translate(movement);

        // Calculate the rotation amount based on the input axis and speed
        float rotationAmount = lefRightInput * rotateSpeed * Time.deltaTime;

        // Rotate the object around its up axis
        droneparent.transform.Rotate(transform.rotation.x, rotationAmount, transform.rotation.z);
    }

    public void LeftStepsFlow(int value)
    {
        switch (value)
        {
            case 0:
                Serialnumber.text = "10";
                textvalue.text = Leftinstructions[LeftStepCount + 1];
                VoiceController1.Instance.StartSpeaking(textvalue.text);
                LeftStepCount++;
                print(LeftStepCount);
                break;

            case 1:
                Serialnumber.text = "11";
                textvalue.text = Leftinstructions[LeftStepCount + 1];
                VoiceController1.Instance.StartSpeaking(textvalue.text);
                LeftStepCount++;
                print(LeftStepCount);
                break;
            case 2:
                Serialnumber.text = "12";
                textvalue.text = Leftinstructions[LeftStepCount + 1];
                VoiceController1.Instance.StartSpeaking(textvalue.text);
                LeftStepCount++;
                print(LeftStepCount);
                break;
            case 3:
                Serialnumber.text = "13";
                progressTracker.currentPhase = ProgessTracker.Phase.RightAxis;
                textvalue.text = Rightinstructions[RightStepCount];
                VoiceController1.Instance.StartSpeaking(textvalue.text);
                //LeftStepCount++;
                print(LeftStepCount);
                break;
        }
    }

    public void RightStepsFlow(int RightValue)
    {
        switch (RightValue)
        {
            case 0:
                Serialnumber.text = "14";
                leftrightup = false;
                textvalue.text = Rightinstructions[RightStepCount + 1];
                VoiceController1.Instance.StartSpeaking(textvalue.text);
                RightStepCount++;
                print(RightStepCount);
                break;

            case 1:
                Serialnumber.text = "15";
                textvalue.text = Rightinstructions[RightStepCount + 1];
                VoiceController1.Instance.StartSpeaking(textvalue.text);
                RightStepCount++;
                print(RightStepCount);
                break;
            case 2:
                Serialnumber.text = "16";
                textvalue.text = Rightinstructions[RightStepCount + 1];
                VoiceController1.Instance.StartSpeaking(textvalue.text);
                RightStepCount++;
                print(RightStepCount);
                break;
            case 3:
                Serialnumber.text = "17";
                textvalue.text = Rightinstructions[RightStepCount + 1];
                VoiceController1.Instance.StartSpeaking(textvalue.text);
                RightStepCount++;
                print(RightStepCount);
                Invoke("DisableBool", 2f);
                EnableDroneBtn.SetActive(true);
                progressTracker.currentPhase = ProgessTracker.Phase.MainController;
                //progressTracker.MainController();
                break;
        }
    }

    public void DisableBool()
    {
        horizontalup = false;
    }

}
