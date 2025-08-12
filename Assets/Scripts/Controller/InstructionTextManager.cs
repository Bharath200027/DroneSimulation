using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InstructionTextManager : MonoBehaviour
{

    [SerializeField]
    private TextMeshProUGUI stepNumber;
    [SerializeField]
    private TextMeshProUGUI stepTitle;
    [SerializeField]
    private TextMeshProUGUI stepDescriptinon;


    private Instructions instructions;

    private static InstructionTextManager instance;

    private static int currentStepNumber = 1;
    private static int lastStep = -1;
    public static InstructionTextManager Instance
    {
        get
        {
            if(instance == null)
            {
                instance = FindObjectOfType<InstructionTextManager>();
                Debug.Log("New Instance For Instructions");
            }
            return instance;
        }
    }

    private void Start()
    {
        instructions = Instructions.Instance;
        currentStepNumber = 1;
        StepController.Instance.Reset();
        LoadInstruction();
    }

    public void LoadInstruction()
    {
        Debug.Log("DEBUG : INSIDE LOAD INSTRUCTION : "+ StepController.Instance.currentStep);
        
        if (lastStep == StepController.Instance.currentStep)
        {
            return;
        }
        lastStep = StepController.Instance.currentStep;
        Debug.Log("INSTRUCTION COUNT : " + instructions.phrases);
        Instruction val = instructions[StepController.Instance.currentStep];

        stepNumber.text = currentStepNumber.ToString(); 
        stepTitle.text = val.title.ToString();
        stepDescriptinon.text = val.description.ToString();

        currentStepNumber++;
        VoiceController1.Instance.StartSpeaking(stepDescriptinon.text);
    }
}
