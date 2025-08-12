using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using BNG;

public class ProgessTracker : MonoBehaviour
{
    public delegate void OnInitiatingNewTask();
    public event OnInitiatingNewTask onInitiatingNewTask;

    [SerializeField]
    private Manager_Step Manager_Step;
    public GameObject Propellor1;
    public GameObject Propellor2;
    public GameObject Propellor3;
    public GameObject Propellor4;
    public GameObject CenterEyeCamera;
    public GameObject DupDrone;
    public GameObject OriginalDrone;
    [SerializeField]
    public GameObject ActivateBTN1;
    public GameObject Mirror;

    public GameObject MainControllerBTN;
    public enum Phase { DroneConneection, BatteryConnection,  LeftAxis, RightAxis, MainController};
    public Phase currentPhase;
    ProgessTracker phasetracker;

    public DroneSimulator droneSimulator;
    public GameObject UI;
    public BNGPlayerController BNGPlayer;

    public GameObject FPV_camera;
    public GameObject TPV_camera;
    public Transform FPV_c;
    public Transform Initial_c;

    public MeshRenderer[] meshes;
    public SkinnedMeshRenderer[] skinnedmeshes;


    [SerializeField]
    private TextMeshProUGUI Serialnumber;
    bool fpv;
    private void Start()
    {
        currentPhase = Phase.DroneConneection;
        fpv = false;
        //ProgessTracker phasetracker = GetComponent<ProgessTracker>();
        meshes = OriginalDrone.GetComponentsInChildren<MeshRenderer>();
        skinnedmeshes = OriginalDrone.GetComponentsInChildren<SkinnedMeshRenderer>();
    }

    public void NotifyInstructor()
    {
        if (onInitiatingNewTask != null)
        {
            onInitiatingNewTask();
        }
    }

    private void Update()
    {
        if(droneSimulator.enabled == true)
        {
            if (InputBridge.Instance.AButtonDown)
            {
                foreach (MeshRenderer mesh in meshes)
                {
                    mesh.enabled = fpv;
                }
                foreach (SkinnedMeshRenderer skinnedMesh in skinnedmeshes)
                {
                    skinnedMesh.enabled = fpv;
                }
                fpv = !fpv;
                print("Camera Change");
                BNGPlayer.MoveCharacterWithCamera = !BNGPlayer.MoveCharacterWithCamera;
                BNGPlayer.RotateCharacterWithCamera = !BNGPlayer.RotateCharacterWithCamera;
                BNGPlayer.ResizeCharacterHeightWithCamera = !BNGPlayer.ResizeCharacterHeightWithCamera;
                
            }

            if (fpv)
            {
                //FPV_camera.SetActive(true);
                //TPV_camera.SetActive(false);
                //FPV_camera.GetComponent<Camera>().enabled = true;
                //TPV_camera.GetComponent<Camera>().enabled = false;
                TPV_camera.transform.SetParent(FPV_c);
                TPV_camera.transform.localPosition = Vector3.zero;
                TPV_camera.transform.localRotation = Quaternion.identity;
                
            }
            else
            {
                //FPV_camera.SetActive(false);
                //TPV_camera.SetActive(true);
                //FPV_camera.GetComponent<Camera>().enabled = false;
                //TPV_camera.GetComponent<Camera>().enabled = true;
                TPV_camera.transform.SetParent(Initial_c);
                TPV_camera.transform.localPosition = Vector3.zero;
                TPV_camera.transform.localRotation = Quaternion.identity;
            }
        }
        
    }

    public void MainController()
    {

        if (currentPhase == Phase.MainController)
        {
            droneSimulator.enabled = true;
            MainControllerBTN.SetActive(false);
            Manager_Step.textvalue.text = "Click on the A button on the right Controller to switch between Third Person View and First Person View";
            
            
            //UI.SetActive(false);
        }
    }

    public void ActivatePropellor()
    {
        ActivateBTN1.SetActive(true);
        Propellor1.GetComponent<PropellerRotate>().enabled = true;
        Propellor2.GetComponent<PropellerRotate>().enabled = true;
        Propellor3.GetComponent<PropellerRotate>().enabled = true;
        Propellor4.GetComponent<PropellerRotate>().enabled = true;
    }

    public void ControllsActivate()
    {
        ActivateBTN1.SetActive(false);
        Serialnumber.text = "9";
        Manager_Step.textvalue.text = Manager_Step.Leftinstructions[0];
        VoiceController1.Instance.StartSpeaking(Manager_Step.textvalue.text);
        currentPhase = Phase.LeftAxis;
        DupDrone.SetActive(false);
        OriginalDrone.SetActive(true);
        Mirror.SetActive(true);
    }
    public void ActivateDupDroneAudio(bool en)
    {
        DupDrone.GetComponent<AudioSource>().enabled = en;
    }
}
