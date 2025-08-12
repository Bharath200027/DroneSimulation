using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     This Class is Used to Play and Stop AudioSource keeping status of User's mute/unmute choice in mind.
public class AudioSourceAction : ActionPerformer
{
    // Variables:
    //   audioSources:
    //     Audiosources to play/stop.
    //
    //   isEnabled:
    //     Depends on true/false value it will play/stop.
    //
    //   delayTime:
    //     Time after which function will execute.

    [SerializeField]
    private AudioSource[] audioSources;
    [SerializeField]
    private bool isEnabled;
    [SerializeField]
    private float delayTime;
     
    public override void PerfromAction()
    {
       StartCoroutine(new DelayHelper().ExecuteDelay(AudioHelper, delayTime));
    }

    private void AudioHelper()
    {
        foreach (AudioSource a in audioSources)
        {
            if (isEnabled)
            {
                a.Play();

                //Checking user's choice, Is audio on mute or not.
                if(VoiceManager.Instance.pauseAudio)
                {
                    a.Pause();
                }
            }
            else
            {
                a.Stop();
            }
        }
    }
}
