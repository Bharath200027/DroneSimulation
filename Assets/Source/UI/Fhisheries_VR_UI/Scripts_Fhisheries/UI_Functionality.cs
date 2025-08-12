using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using System.Runtime.CompilerServices;
//using UnityEngine.UIElements;
using UnityEngine.UI;

using System;
using TMPro;
//using static System.Net.Mime.MediaTypeNames;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;

//using UnityEngine.UIElements;

//using System.Drawing;

public class UI_Functionality : MonoBehaviour
{

   // UserManager userManager;

    private TouchScreenKeyboard keyboard;
    [SerializeField] private TMP_InputField[] resetPasswordInputFields;
    [SerializeField] private TMP_InputField otpInputFields_ForgotPass;
    [SerializeField] private GameObject password_requirement_password_popup;
    [SerializeField] private GameObject password_donotmatch;
    [SerializeField] private TextMeshProUGUI[] password_requirements;
    [SerializeField] private Button Reset;
    [SerializeField] private Button Verify;
    [SerializeField] private Button[] ModuleButtons;
    [SerializeField] private GameObject[] ModuleScrollviews;

    bool correct = false;
    [SerializeField] float totalTime;
    [SerializeField] TextMeshProUGUI TimerText;
    private float currentTime; // Current time for the timer
    private void Start()
    {
        // userManager = GetComponent<UserManager>();

        currentTime = 0f;
      //  resetPasswordInputFields[1].interactable = false;
       // Reset.interactable = false;
       // Verify.interactable = false;
        correct = false;
        Selected_Module(0);
    }
    private void Update()
    {
        if (currentTime <= 0f)
        {
            currentTime = 0f;
        }
        else
        {
            currentTime -= Time.deltaTime;
            TimerText.text = FormatTime(currentTime);
        }

    }

    public void ShowKeyboard()
    {
        keyboard = TouchScreenKeyboard.Open("", TouchScreenKeyboardType.Default);
    }

    public void check_password_requirements()
    {

        Color defaultcolor = new Color32(210,210,210,255);
        bool[] checkbox=new bool[password_requirements.Length];
        Hashtable keyValuePairs=new Hashtable();
    
        if (resetPasswordInputFields[0].text.Any(char.IsDigit))
        {
            password_requirements[0].color = Color.black;
            keyValuePairs.Add("digit", true);
        }
        else
        {
            keyValuePairs.Add("digit", false);
            password_requirements[0].color = defaultcolor;
        }
        if (resetPasswordInputFields[0].text.Any(char.IsUpper)) 
        {
            password_requirements[1].color = Color.black;
            keyValuePairs.Add("UpperCase", true);
        }
        else
        {
            keyValuePairs.Add("UpperCase", false);
            password_requirements[1].color = defaultcolor;
        }
        if (resetPasswordInputFields[0].text.Any(char.IsLower))
        {
            password_requirements[2].color = Color.black;
            keyValuePairs.Add("LowerCase", true);
        }
        else
        {
            password_requirements[2].color = defaultcolor;
            keyValuePairs.Add("LowerCase", false);
        }
        if (Regex.IsMatch(resetPasswordInputFields[0].text, @"[!@#$%^&*()\-_=+[\]{};:,<.>/?]"))
        {
            password_requirements[3].color = Color.black;
            keyValuePairs.Add("SpecialChar", true);
        }
        else
        {
            password_requirements[3].color = defaultcolor;
            keyValuePairs.Add("SpecialChar", false);
        }
        if (resetPasswordInputFields[0].text.Length > 8)
        {
            password_requirements[4].color = Color.black;
            keyValuePairs.Add("MinLength", true);

        }
        else
        {
            password_requirements[4].color = defaultcolor;
            keyValuePairs.Add("MinLength", false);
        }
        bool allValuesAreSame =true;

        // Iterate through the values and compare them
        foreach (var Value in keyValuePairs.Values)
        {
            if (!Value.Equals(true))
            {
                allValuesAreSame = false;
                break;
            }
        }
        if (allValuesAreSame)
        {
            password_requirement_password_popup.SetActive(false);
            resetPasswordInputFields[1].interactable = true;
        }
        else
        {
            password_requirement_password_popup.SetActive(true);
            resetPasswordInputFields[1].interactable = false;
        }
    }

    public void checkPasswordMatch(TMP_InputField feild)
    {
        
        if (feild.text.Trim() != resetPasswordInputFields[0].text.Trim())
        {
            password_donotmatch.SetActive(true);
            Reset.interactable = false;
        }
        else
        {
            password_donotmatch.SetActive(false);
            Reset.interactable = true;
        }
    }
    
    public void checkOTPLength()
    {
        if (otpInputFields_ForgotPass.text.Length < 4)
        {
            Verify.interactable = false;
        }
        else
        {
            Verify.interactable = true;
        }
    }
    public void Selected_Module(int module)
    {
        for (int i= 0;i < ModuleButtons.Length;i++)
        {
            if (module == i)
            {
                ModuleButtons[i].gameObject.GetComponent<Image>().enabled = true;
                ModuleButtons[i].gameObject.GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
                ModuleScrollviews[i].SetActive(true);
            }
            else
            {
                ModuleButtons[i].gameObject.GetComponent<Image>().enabled = false;
                ModuleButtons[i].gameObject.GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
                ModuleScrollviews[i].SetActive(false);
            }
        }
    }

    public void setTimer()
    {
        currentTime = totalTime * 60;
    }
    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        return string.Format( "Time Remaining: "+"{0:00}:{1:00}"+"/"+totalTime+":00" , minutes, seconds);
    }
    public void activatebutton(Button button)
    {
        button.interactable = true;
    }
    public void deactivatebutton(Button button)
    {
        button.interactable = false;
    }
}


