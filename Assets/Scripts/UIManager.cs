using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{

    public VoiceController1 speakText;
    public TextMeshProUGUI content;

    public void startSpeaking()
    {
        speakText.StartSpeaking(content.text);
    }
}
