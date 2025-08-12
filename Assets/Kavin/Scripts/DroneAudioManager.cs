using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;

public class DroneAudioManager : MonoBehaviour
{
    public AudioSource audioSource;
    public float pitchChangeSpeed = 0.2f; // Speed at which pitch changes
    public float normal = 0.8f;
    public float minPitch = 0.5f; // Minimum pitch value
    public float maxPitch = 2.0f; // Maximum pitch value



    private void Update()
    {
        if (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.x) >= 0.5f || Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.y) >= 0.5f)
        {
            float newPitch = audioSource.pitch +  pitchChangeSpeed * Time.deltaTime;
            newPitch = Mathf.Clamp(newPitch, minPitch, maxPitch);
            audioSource.pitch = newPitch;
        }
        else if (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.x) <= 0.5f || Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.y) <= 0.5f)
        {
            float newPitch = audioSource.pitch + -pitchChangeSpeed * Time.deltaTime;
            newPitch = Mathf.Clamp(newPitch, normal, maxPitch);
            audioSource.pitch = newPitch;
        }
        else if (Mathf.Abs(InputBridge.Instance.RightThumbstickAxis.x) >= 0.5f || Mathf.Abs(InputBridge.Instance.RightThumbstickAxis.y) >= 0.5f)
        {
            float newPitch = audioSource.pitch + pitchChangeSpeed * Time.deltaTime;
            newPitch = Mathf.Clamp(newPitch, minPitch, maxPitch);
            audioSource.pitch = newPitch;
        }
        else if (Mathf.Abs(InputBridge.Instance.RightThumbstickAxis.x) <= 0.5f || Mathf.Abs(InputBridge.Instance.RightThumbstickAxis.y) <= 0.5f)
        {
            float newPitch = audioSource.pitch + -pitchChangeSpeed * Time.deltaTime;
            newPitch = Mathf.Clamp(newPitch, normal, maxPitch);
            audioSource.pitch = newPitch;
        } 
    }
}
