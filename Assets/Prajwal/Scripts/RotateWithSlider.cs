using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateWithSlider : MonoBehaviour
{
    public float inputMinSlideVal, inputMaxSlideVal, outputMinPR, outputMaxPR;

    public Transform slider;

    public axis AxisOfRotation;
    public enum axis
    {
        x_axis,
        y_axis,
        z_axis
    }
    private void Update()
    {
        if(slider)
        {
            MapValue(slider.transform.localPosition.x);
        }
    }
    public void MapValue(float sliderValue)
    {
        print("input Value :" + sliderValue);
        // Ensure the input value is clamped within the input range.
        sliderValue = Mathf.Clamp(sliderValue, inputMinSlideVal, inputMaxSlideVal);

        // Calculate the ratio of how far the input value is between the input range.
        float inputRange = inputMaxSlideVal - inputMinSlideVal;
        float outputRange = outputMaxPR - outputMinPR;
        float ratio = (sliderValue - inputMinSlideVal) / inputRange;

        // Map the ratio to the output range and return the result.
        float mappedValue = (ratio * outputRange) + outputMinPR;
        Vector3 locaAng;
        if (slider.hasChanged)
        {
            slider.hasChanged = false;
            if (AxisOfRotation == axis.x_axis)
            {
                locaAng = new Vector3(mappedValue, transform.localEulerAngles.y, transform.localEulerAngles.z);
            }
            else if (AxisOfRotation == axis.y_axis)
            {
                locaAng = new Vector3(transform.localEulerAngles.x, mappedValue, transform.localEulerAngles.z);
            }
            else
            {
                locaAng = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, mappedValue);
            }
            //return mappedValue;
            transform.eulerAngles = locaAng;// new Vector3(mappedValue, 0, 0);
            print("Rotate Angle :" + mappedValue);
        }
    }
}
