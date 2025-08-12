using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BatteryManager : MonoBehaviour
{
    [SerializeField]
    private ProgessTracker progressTracker;
    [SerializeField]
    private TextMeshProUGUI Serialnumber;

    [SerializeField]
    private GameObject Batterbtn;
    [SerializeField]
    private GameObject BatterbtnArrow;
    [SerializeField]
    private GameObject BatterbtnCanvas;
    [SerializeField]
    private InstructionManager instructionManager;
    [SerializeField]
    private GameObject DroneArrow;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BatteryStart()
    {
        if(progressTracker.currentPhase == ProgessTracker.Phase.BatteryConnection)
        {
            BatterbtnArrow.SetActive(true);
            Batterbtn.GetComponent<BoxCollider>().enabled = true;
            Batterbtn.GetComponent<ButtonBTNCollide>().enabled = true;
            
        }
    }

    public void BatteryDisable()
    {
        BatterbtnArrow.SetActive(false);
        Batterbtn.GetComponent<ButtonBTNCollide>().enabled = false;
        BatterbtnCanvas.SetActive(true);
        VoiceController1.Instance.StartSpeaking("Welcome to Edge TX");
        StartCoroutine(delayInstructions());
        
        

    }
    IEnumerator delayInstructions()
    {
        yield return new WaitForSeconds(2);
        Serialnumber.text = "6";
        instructionManager.textvalue.text = instructionManager.textcontent[5];
        VoiceController1.Instance.StartSpeaking(instructionManager.textvalue.text);
        DroneArrow.SetActive(true);
    }
}
