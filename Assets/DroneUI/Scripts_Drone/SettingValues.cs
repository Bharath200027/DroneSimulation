using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingValues : MonoBehaviour
{
    [SerializeField] int Total_Hints;
    [SerializeField] TMP_InputField Hints;
    [SerializeField] Toggle AutoHide_InstructionPanel;
    [SerializeField] Toggle ObjectHighlighter;
    [SerializeField] Toggle InstructionPanel;


    static public int Number_of_Hints;
    static public bool autoHide_InstructionPanel;
    static public bool objectHighlighter;
    static public bool instructionPanel;

    void Start()
    {
        Hints.characterLimit= Total_Hints;
        Number_of_Hints = int.Parse(Hints.text);
        autoHide_InstructionPanel = AutoHide_InstructionPanel.isOn;
    }

    // Update is called once per frame
    void Update()
    {
        autoHide_InstructionPanel = AutoHide_InstructionPanel.isOn;
       
    }
    public void Increment_Hints()
    {
        
        int currentValue = int.Parse(Hints.text); // Get the current value from the input field
        if(currentValue < Number_of_Hints)
        {
            Debug.Log("Here");
            currentValue++; // Increment the value
            Hints.text = currentValue.ToString();
        }
        
    }
    public void Decrement_Hints()
    {

        int currentValue = int.Parse(Hints.text); // Get the current value from the input field
        if (currentValue > 0)
        {
            currentValue--; // Increment the value
            Hints.text = currentValue.ToString();
        }

    }
    public void updateHints()
    {

    }
}
