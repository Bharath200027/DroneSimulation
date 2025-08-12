using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MainSceneBatterySnap : GrabbableEvents
{
    public ProgessTracker Progess;
    [SerializeField]
    private InstructionManager instructionManager;
    public GameObject SnapObject;
    public GameObject SnapPosition;
    public Grabbable grabpt;
    Grabber grabberHolding;
    public GameObject FVPArrow;
    public GameObject EBtn;
    public GameObject EBtnArrow;


    [SerializeField]
    private TextMeshProUGUI Serialnumber;
    public override void OnGrab(Grabber grabber)
    {
        grabberHolding = grabber;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == SnapObject)
        {
            print("Triggered with the collider");
            grabpt.DropItem(grabberHolding);
            this.transform.position = SnapPosition.transform.position;
            this.transform.rotation = SnapPosition.transform.rotation;
            GetComponent<AudioSource>().enabled = true;
            //grabpt.DropItem(null, true, true);           
            RemoveComponent();
        }
    }

    public void RemoveComponent()
    {
        print("Remove Component");
        gameObject.GetComponent<Grabbable>().enabled = false;
        Destroy(gameObject.GetComponent<Rigidbody>());
        FVPArrow.SetActive(false);
        Serialnumber.text = "7";
        instructionManager.textvalue.text = instructionManager.textcontent[6];
        VoiceController1.Instance.StartSpeaking(instructionManager.textvalue.text);
        EBtnArrow.SetActive(true);
        EBtn.GetComponent<DroneSwitchManager>().secondtime = true;
        EBtn.GetComponent<BoxCollider>().enabled = true;
    }

    public void ChangePhase()
    {

    }
}
