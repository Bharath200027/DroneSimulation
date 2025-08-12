using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTSController : MonoBehaviour
{
    public Button Speak;

    public TextMeshProUGUI textSpeak;

   public VoiceController1 voiceController1_script;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void startSpeakingTTS()
    {
        voiceController1_script.StartSpeaking(textSpeak.text);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
