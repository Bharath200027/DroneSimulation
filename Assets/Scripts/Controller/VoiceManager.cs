using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoiceManager : MonoBehaviour
{
    private static VoiceManager _instance;
    public bool pauseAudio = false;
    AudioSource[] allAudioSources;
    string lastInstruction;
    // Start is called before the first frame update
    void Start()
    {
        pauseAudio = false;
        allAudioSources = FindObjectsOfType<AudioSource>();// as AudioSource[];
    }

    public static VoiceManager Instance
    {
        get
        {
            if (_instance == null) 
                _instance = FindObjectOfType<VoiceManager>(true);
            return _instance;
        }
    }


    public void speech_init_func(string str)
    {
        if (!pauseAudio)
        {
            StartCoroutine(speech_int(str));
        }
    }

    public void destroy_speech()
    {
        StartCoroutine(destSpeechCour());
    }


    IEnumerator destSpeechCour()
    {
        //WindowsVoice.destroySpeech();
        yield return null;
    }

    public IEnumerator speech_int(string text)
    {
        if(text != null)
            lastInstruction = text;
        /*WindowsVoice.destroySpeech();
        WindowsVoice.initSpeech();
        if(lastInstruction != null)
            WindowsVoice.speak(lastInstruction);*/
        yield return null;
    }

    public void StopAllAudio()
    {
        foreach (var audio in allAudioSources)
        {
            if (audio.isPlaying)
            {
                audio.Pause();
            }
        }

    }

    public void PlayAllAudio()
    {
        foreach (var audio in allAudioSources)
        {
            audio.UnPause();
        }
    }
    
}
