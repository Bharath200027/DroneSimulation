using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FlashLightBehavior : MonoBehaviour
{
     Material firstMaterial;
    public Material alternateMaterial;
    public GameObject flashLightButton;
    public Light flashLight ;
    public float intensityLow, intensityMed, intensityHigh;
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
                flashLight.intensity = intensityLow;
                flashLightButton.GetComponentInChildren<Renderer>().material = alternateMaterial;
                break;
            case 2:
                flashLight.intensity = intensityMed;
                break;
            case 3:
                flashLight.intensity = intensityHigh;
                break;
            case 4:
                flashLight.innerSpotAngle = 0;
                flashLightButton.GetComponent<Renderer>().material = firstMaterial;
                flashLight.intensity = 0;
                intensity = 0;
                break;
            default:

                break;
        }

        if(eventCallCount==3)
        {
            unityEventExecuteAfterCycle.Invoke();
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
