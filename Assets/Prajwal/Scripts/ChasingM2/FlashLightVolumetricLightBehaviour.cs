using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FlashLightVolumetricLightBehaviour : MonoBehaviour
{
    Material firstMaterial;
    public Material alternateMaterial;
    public GameObject flashLightButton;
    public Light flashLight;
    public float intensityLow, intensityMed, intensityHigh;
    public GameObject[] flashLights;
    
    public UnityEvent unityEventExecuteAfterCycle;
    int intensity;
    int eventCallCount;
    // Start is called before the first frame update
    void Start()
    {
        intensity = 0;
        eventCallCount = 0;
        firstMaterial = flashLightButton.GetComponent<Renderer>().material;
    }

    public void changeIntensity()
    {
        intensity++;
        eventCallCount++;
        switch (intensity)
        {
            case 1:
                turnOnOneLight(0);
                flashLight.intensity = intensityLow;
                flashLightButton.GetComponentInChildren<Renderer>().material = alternateMaterial;
                break;
            case 2:
                turnOnOneLight(1);
                flashLight.intensity = intensityMed;
                break;
            case 3:
                turnOnOneLight(2);
                flashLight.intensity = intensityHigh;
                break;
            case 4:
                turnOnOneLight(-1);
                flashLightButton.GetComponent<Renderer>().material = firstMaterial;
                //flashLight.intensity = 0;
                intensity = 0;
                flashLight.innerSpotAngle = 0;
                flashLight.intensity = 0;
                break;
            default:

                break;
        }

        if (eventCallCount == 3)
        {
            unityEventExecuteAfterCycle.Invoke();
        }
    }

    void turnOnOneLight(int index)
    {
        for (int i = 0; i < flashLights.Length; i++)
        {
            if(i==index)
            {
                flashLights[i].SetActive(true);
            }
            else
            {
                flashLights[i].SetActive(false);
            }
        }
    }
}
