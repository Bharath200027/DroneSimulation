using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThreeDButtonInteract : MonoBehaviour
{
    public Animator anim;
    bool animationPlaying;
    bool clicked;
    bool fingerInside;
    void Start()
    {
        animationPlaying = false;
        clicked = false;
        fingerInside = false;
    }
    private void OnTriggerEnter(Collider other)
    {


        if (fingerInside == false && animationPlaying == false && other.gameObject.GetComponent<UITrigger>() != null)
        {
            fingerInside = true;
            clicked = !clicked;


            if (clicked == true)
            {
                VoiceManager.Instance.pauseAudio = true;
                VoiceManager.Instance.destroy_speech();
                VoiceManager.Instance.StopAllAudio();

                PlayAnimation_state(anim, "ButtonAnim");
            }
            else
            {
                VoiceManager.Instance.pauseAudio = false;
                VoiceManager.Instance.PlayAllAudio();
                PlayAnimation_state(anim, "ButtonAnimRevs");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<UITrigger>() != null)
        {
            fingerInside = false;

        }
    }
    public void PlayAnimation_state(Animator anim, string animationState)
    {
        anim.Play(animationState);
        StartCoroutine(CheckAnimationState(anim));
    }

    IEnumerator CheckAnimationState(Animator anim)
    {
        yield return new WaitForEndOfFrame();
        while (anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            animationPlaying = true;
            float norm_time = anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
            yield return null;
        }
        animationPlaying = false;
    }
   
}
