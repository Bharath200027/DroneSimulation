using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DroneSwitchManager : MonoBehaviour
{
    [SerializeField]
    private ProgessTracker progressTracker;


    [SerializeField]
    private TextMeshProUGUI Serialnumber;

    public bool secondtime;

    [SerializeField]
    private BatteryManager batteryManager;

    [SerializeField]
    private InstructionManager instructionManager;

    [SerializeField]
    private Vector3 targetLocalEulerAngles = new Vector3(0, 0, 0);
    public float rotationSpeed = 1.0f;

    private Vector3 initialLocalEulerAngles;
    private Vector3 targetLocalEuler;
    private bool isRotating = false;
    [SerializeField]
    private int cnt = 0;

    public DroneConnectionManager droneConnectionManager;

    public bool switchedOff = false;
    public bool tointeract = true;

    public GameObject FirstSwitch;
    public GameObject SecondSwitch;
    public GameObject ThirdSwitch;
    public GameObject FouthSwitch;
    public GameObject FirstSwitchArrow;
    public GameObject SecondSwitchArrow;
    public GameObject ThirdSwitchArrow;
    public GameObject FouthSwitchArrow;

    private void Start()
    {
        initialLocalEulerAngles = transform.localEulerAngles;
        targetLocalEuler = targetLocalEulerAngles;
        if(progressTracker.currentPhase == ProgessTracker.Phase.DroneConneection)
        {
            //FirstSwitch.GetComponent<BoxCollider>().enabled = true;
            FirstSwitch.GetComponent<BoxCollider>().enabled = true;
            FirstSwitchArrow.SetActive(true);
            Serialnumber.text = "1";
            instructionManager.textvalue.text = instructionManager.textcontent[0];
            VoiceController1.Instance.StartSpeaking(instructionManager.textvalue.text);
        }
    }

   
    private void OnTriggerEnter(Collider other)
    {
        if(other.name == "UI Trigger")
        {
            if(this.name == "FirstSwitch")
            {
                print("1111");
                if (cnt % 2 == 0)
                {
                    StartCoroutine(RotateOverTime());
                    switchedOff = true;
                }

                else
                {
                    StartCoroutine(RotateOverTime());
                    switchedOff = false;
                }
                cnt++;
                FirstSwitchArrow.SetActive(false);
                Serialnumber.text = "2";
                instructionManager.textvalue.text = instructionManager.textcontent[1];
                VoiceController1.Instance.StartSpeaking(instructionManager.textvalue.text);

                FirstSwitch.GetComponent<BoxCollider>().enabled = false;
                SecondSwitch.GetComponent<BoxCollider>().enabled = true;
                SecondSwitchArrow.SetActive(true);

            }
            if (this.name == "SecondSwitch")
            {
                print("2222");
                if (cnt % 2 == 0)
                {
                    StartCoroutine(RotateOverTime());
                    switchedOff = true;
                }

                else
                {
                    StartCoroutine(RotateOverTime());
                    switchedOff = false;
                }
                cnt++;
                SecondSwitchArrow.SetActive(false);
                Serialnumber.text = "3";
                instructionManager.textvalue.text = instructionManager.textcontent[2];
                VoiceController1.Instance.StartSpeaking(instructionManager.textvalue.text);
                SecondSwitch.GetComponent<BoxCollider>().enabled = false;
                ThirdSwitch.GetComponent<BoxCollider>().enabled = true;
                ThirdSwitchArrow.SetActive(true);
            }
            if (this.name == "ThirdSwitch" && !secondtime)
            {
                print("3333");
                if (cnt % 2 == 0)
                {
                    StartCoroutine(RotateOverTime());
                    switchedOff = true;
                }

                else
                {
                    StartCoroutine(RotateOverTime());
                    switchedOff = false;
                }
                cnt++;
                ThirdSwitchArrow.SetActive(false);
                Serialnumber.text = "4";
                instructionManager.textvalue.text = instructionManager.textcontent[3];
                VoiceController1.Instance.StartSpeaking(instructionManager.textvalue.text);
                ThirdSwitch.GetComponent<BoxCollider>().enabled = false;
                FouthSwitch.GetComponent<BoxCollider>().enabled = true;
                FouthSwitchArrow.SetActive(true);
            }
            if (this.name == "FourthSwitch")
            {
                print("4444");
                if (cnt % 2 == 0)
                {
                    StartCoroutine(RotateOverTime());
                    switchedOff = true;
                }

                else
                {
                    StartCoroutine(RotateOverTime());
                    switchedOff = false;
                }
                cnt++;
                FouthSwitchArrow.SetActive(false) ;
                FouthSwitch.GetComponent<BoxCollider>().enabled = false;
                Serialnumber.text = "5";
                instructionManager.textvalue.text = instructionManager.textcontent[4];
                VoiceController1.Instance.StartSpeaking(instructionManager.textvalue.text);
                progressTracker.currentPhase = ProgessTracker.Phase.BatteryConnection;
                batteryManager.BatteryStart();
            }
        }
        if (other.name == "UI Trigger" && secondtime)
        {
            if (cnt % 2 == 0)
            {
                StartCoroutine(RotateOverTime());
                switchedOff = true;
            }

            else
            {
                StartCoroutine(RotateOverTime());
                switchedOff = false;
            }
            cnt++;
            ThirdSwitch.GetComponent<BoxCollider>().enabled = false;
            ThirdSwitchArrow.SetActive(false) ;
            Serialnumber.text = "8";
            instructionManager.textvalue.text= instructionManager.textcontent[7];
            VoiceController1.Instance.StartSpeaking(instructionManager.textvalue.text);
            progressTracker.ActivatePropellor();
            progressTracker.ActivateDupDroneAudio(true);

        }



    }

    private IEnumerator RotateOverTime()
    {
        isRotating = true;
        float elapsedTime = 0;
        if(cnt %2 == 0)
        {
            while (elapsedTime < rotationSpeed)
            {
                // Interpolate between initial local Euler angles and target local Euler angles
                Vector3 newLocalEuler = Vector3.Lerp(initialLocalEulerAngles, targetLocalEuler, elapsedTime / rotationSpeed);
                transform.localEulerAngles = newLocalEuler;

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Ensure final local Euler angles are exactly the target local Euler angles
            transform.localEulerAngles = targetLocalEuler;
            isRotating = false;
        }

        else
        {
            while (elapsedTime < rotationSpeed)
            {
                // Interpolate between initial local Euler angles and target local Euler angles
                Vector3 newLocalEuler = Vector3.Lerp(targetLocalEuler, initialLocalEulerAngles, elapsedTime / rotationSpeed);
                transform.localEulerAngles = newLocalEuler;

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Ensure final local Euler angles are exactly the target local Euler angles
            transform.localEulerAngles = initialLocalEulerAngles;
            isRotating = false;
        }


    }

}
