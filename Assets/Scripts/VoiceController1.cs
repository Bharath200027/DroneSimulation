using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Android;
using Meta.WitAi.TTS.Utilities;
using UnityEngine.Windows;
using System;

public class VoiceController1 : MonoBehaviour
{
    [Header("Core TTSSpeaker")]
    public TTSSpeaker _speaker;
    public string textToSpeakMain;
    [Header("Splitting Properties")]
    public List<string> textToTalk = new List<string>();
    public int currentTextCount = 0;
    public bool allowToSpeak = false;

    private static VoiceController1 _instance;
    public static VoiceController1 Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindObjectOfType<VoiceController1>(true);
            return _instance;
        }
    }


    private void Update()
    {
        if (BNG.InputBridge.Instance.YButtonDown || UnityEngine.Input.GetKeyDown(KeyCode.M))
        {
            StartSpeaking(textToSpeakMain);
            //Debug.Log(textToSpeakMain);

        }
    }

    public void StartSpeaking(string message)
    {
        if (message.Length == 0)
        {
            Debug.LogError("No text provided " + message.Length.ToString());
            return;
        }
        /*textToTalk.Clear();
        _speaker.Stop();*/
        StopSpeaking();
        // textToTalk =  SplitText(message);
        SplitText(message);
        SayPhrase(textToTalk[0]);
    }

    // Either say the current phrase or stop talking/loading
    public void SayPhrase(string text)
    {
        currentTextCount = 0;
        if (_speaker.IsLoading || _speaker.IsSpeaking)
        {
            _speaker.Stop();
        }
        else
        {
            _speaker.Speak(text);
            //Debug.Log("Speaking text " + text);
        }
    }

    public void SplitText(string input)
    {
        string[] subString;
        allowToSpeak = true;
        char[] del = { ' ' };
        // subString.Join(subString.ToArray());
        //List<string> mainString = new List<string>();
        subString = input.Split(del, StringSplitOptions.RemoveEmptyEntries);
        //foreach (string s in subString)
        //{
        //    Debug.Log(s);
        //}
        string str = "";
        foreach (string s in subString)
        {

            str = str + s + " ";
            if (CheckCondition(str))
            {
                // Debug.Log("Answer");
                if (str.Length != 0)
                {
                    //Debug.Log(str);
                    textToTalk.Add(str);
                }
                str = "";
            }
            else
            {
                // Debug.Log("In else part:::::::" + str);
            }
        }
        if (str.Length != 0)
        {
            textToTalk.Add(str);
        }
    }

    public bool CheckCondition(string input)
    {
        if (input.Length > 120 || input.Contains(".") || input.Contains(","))
        {
            return true;
        }
        return false;
    }

    public void OnFinishSpeaking()
    {
        print("Speak Completed");
        if (textToTalk.Count - 1 > currentTextCount)
        {
            _speaker.Stop();
            currentTextCount++;
            _speaker.Speak(textToTalk[currentTextCount]);
        }
        else
        {
            textToTalk.Clear();
            allowToSpeak = false;
        }
    }

    public void StopSpeaking()
    {
        _speaker.Stop();
        textToTalk.Clear();
        allowToSpeak = false;
    }
}