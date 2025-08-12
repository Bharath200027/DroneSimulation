using UnityEngine;

public class ClampAction : MonoBehaviour
{
    [SerializeField]
    private float min, max;
    [SerializeField]
    private bool xAxis, yAxis, zAxis;
    [Space]
    [Header("Object to Clamp")]
    [SerializeField]
    private Transform transformObj;
    [Space]
    [Header("Want to Enable for What Rotation or Position?")]
    [SerializeField]
    private bool isPosition;
    [SerializeField]
    private bool isRotation;
    [SerializeField]
    private bool isClampEnabled = false;
    [SerializeField]
    private float errorValue;
    [HideInInspector]
    private bool isMax, isMin;

    [SerializeField]
    private ActionPerformer[] onMin, onMax, inMiddle;

    [SerializeField]
    private int rotateOnce = -1;

    private bool isEnabled;
    private Vector3 lastValue;

    private void Start()
    {
        SetEnableStatus(isClampEnabled);
    }
    public void SetEnableStatus(bool b)
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(() =>
        {
           isEnabled = b;
           lastValue = transformObj.localPosition;
        },
        0.5f)); 
    }

    public void SetMaxValue(float f)
    {
        max = f;
    }

    public void SetMinValue(float f)
    {
        min = f;
    }

    void Update()
    {
        if(isEnabled)
        {
            if(isPosition)
            {
                ClampPosition();
            }
            else if(isRotation)
            {
                ClampRotation();
            }


            if(rotateOnce == 1)
            {
                if(isMax)
                {
                    CallActions(onMax);
                }
                else if(isMin)
                {
                    CallActions(onMin);
                }
                else
                {
                    CallActions(inMiddle);
                }
            }

        }
    }


    private void CallActions(ActionPerformer[] ac)
    {
        foreach(ActionPerformer a in ac)
        {
            a.PerfromAction();
        }
        rotateOnce = 0;
    }

    private void ClampPosition()
    {
        
        Vector3 pos = transformObj.localPosition;
        if (xAxis)
        {
            if (pos.x < min)
            {
                Debug.Log("Min True");
                transformObj.localPosition = new Vector3(min, lastValue.y, lastValue.z);
                isMin = true;
                rotateOnce = 1;
            }
                
            else if(pos.x > max)
            {
                Debug.Log("Max True");
                transformObj.localPosition = new Vector3(max, lastValue.y, lastValue.z);
                isMax = true;
                rotateOnce = 1;
            }
            else if ((pos.x <= max - errorValue && isMax) || ( pos.x >= min + errorValue && isMin))
            {
                Debug.Log("Min Max False");
                isMin = isMax = false;
                rotateOnce = 1;
            }

                
        }
        if (yAxis)
        {
            if (pos.y < min)
            {
                Debug.Log("Min True");
                transformObj.localPosition = new Vector3(lastValue.x, min, lastValue.z);
                isMin = true;
                rotateOnce = 1;
            }
            else if (pos.y > max)
            {
                Debug.Log("Max True");
                transformObj.localPosition = new Vector3(lastValue.x, max, lastValue.z);
                isMax = true;
                rotateOnce = 1;
            }
            else if ((pos.y <= max - errorValue && isMax) || (pos.y >= min + errorValue && isMin))
            {
                Debug.Log("Min Max False");
                isMin = isMax = false;
                rotateOnce = 1;
            }
        }
        if (zAxis)
        {
            if (pos.z < min)
            {
                transformObj.localPosition = new Vector3(lastValue.x, lastValue.y, min);
                isMin = true;
                rotateOnce = 1;
            }
                
            else if (pos.z > max)
            {
                transformObj.localPosition = new Vector3(lastValue.x, lastValue.y, max);
                isMax = true;
                rotateOnce = 1;
            }
            else if ((pos.z <= max - errorValue && isMax) || (pos.z >= min + errorValue && isMin))
            {
                isMin = isMax = false;
                rotateOnce = 1;
            }
        }
    }

    private void ClampRotation()
    {
        Vector3 rot = transformObj.localRotation.eulerAngles;
        if (xAxis)
        {
            if (rot.x <= min)
            {
                transformObj.localRotation = Quaternion.Euler(new Vector3(min, lastValue.y, lastValue.z));
                isMin = true;
            }
                
            else if (rot.x >= max)
            {
                transformObj.localRotation = Quaternion.Euler(new Vector3(max, lastValue.y, lastValue.z));
                isMax = true;
            }
                
            else
            {
                lastValue = transformObj.localRotation.eulerAngles;
                isMin = isMax = false;
            }
                
        }
        if (yAxis)
        {
            if (rot.y <= min)
            {
                transformObj.localRotation = Quaternion.Euler(new Vector3(lastValue.x, min, lastValue.z));
                isMin = true;
            }
            else if (rot.y >= max)
            {
                transformObj.localRotation = Quaternion.Euler(new Vector3(lastValue.x, max, lastValue.z));
                isMax = true;
            } 
            else
            {
                lastValue = transformObj.localRotation.eulerAngles;
                isMin = isMax = false;
            }
                
        }
        if (zAxis)
        {
            if (rot.z <= min)
            {
                transformObj.localRotation = Quaternion.Euler(new Vector3(lastValue.x, lastValue.y, min));
                isMin = true;
            }
               
            else if (rot.z >= max)
            {
                transformObj.localRotation = Quaternion.Euler(new Vector3(lastValue.x, lastValue.y, max));
                isMax = true;
            }
                
            else
            {
                lastValue = transformObj.localRotation.eulerAngles;
                isMin = isMax = false;
            }
                
        }
    }
}
