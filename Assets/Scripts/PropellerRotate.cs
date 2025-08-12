using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropellerRotate : MonoBehaviour
{
    public float minrotate = 15f;
    public float maxrotate = 30f;
    public bool positiverotate;
    private int sign;
    float temp=0;
    private void Start()
    {
        temp = 0;
        if(positiverotate)
        {
            sign = 1;
        }
        else
        {
            sign = -1;
        }


    }
    void Update()
    {

        if ((Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.x) >= 0.5f) || (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.y) >= 0.5f))
        {
            temp = maxrotate * Mathf.Max(((InputBridge.Instance.LeftThumbstickAxis.x + 1) / 2), ((InputBridge.Instance.LeftThumbstickAxis.y + 1) / 2));
            transform.Rotate(0f, sign*temp, 0f);
            //print("Speed :"+temp);
        }

        else if ((Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.x) < 0.5f) || (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.y) < 0.5f))
        {
            float tempMin;
            tempMin = minrotate * Mathf.Max(((InputBridge.Instance.LeftThumbstickAxis.x + 1) / 2), ((InputBridge.Instance.LeftThumbstickAxis.y + 1) / 2));
            transform.Rotate(0f,sign* tempMin, 0f);
            //print("Speed :" + temp);

            if((Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.x)== 0f) && (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.y)== 0f))
            {
                transform.Rotate(0f,sign* temp, 0f);
                //print("Speed :" + temp);
            }
        }

        else
        {
            transform.Rotate(0f,sign* temp, 0f);
            //print("Speed :" + temp);
        }
    }
}
