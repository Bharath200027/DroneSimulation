using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCallAction : MonoBehaviour
{
    //[SerializeField] private Transform Object;
    public CharacterRole operationType;
    public enum CharacterRole
    {
        greaterthan, lessthan, both
    }
    [SerializeField] private bool xAxis, yAxis;
    [SerializeField] private float xAxis_value, yAxix_value;
    [Header("use only in case of both")]
    [SerializeField] private float xMin, yMin;
    [SerializeField]
    private bool marginCrossed = false;
    [SerializeField]
    private ActionPerformer[] onMarginCrossed;

    
    [SerializeField] private bool t_greaterthan = false;
    [SerializeField] private bool t_lessthan = false;
    [SerializeField] private bool t_both = false;
    // Start is called before the first frame update
    void Start()
    {
         t_greaterthan = false;
         t_lessthan = false;
         t_both = false;
        marginCrossed = false;
        switch(operationType)
        {

            case CharacterRole.greaterthan:
                t_greaterthan = true;
                break;
            case CharacterRole.lessthan:
                t_lessthan = true;
                break;
            case CharacterRole.both:
                t_both = true;
                break;
        }
    }


    
    // Update is called once per frame
    void Update()
    {
        if(!marginCrossed)
        {
            //Debug.Log(transform.localEulerAngles.x);
            if(t_greaterthan)
            {
                if (xAxis && yAxis)
                {
                    if (transform.localEulerAngles.x >= xAxis_value && transform.localEulerAngles.x < 360 - xAxis_value || transform.localEulerAngles.y >= yAxix_value && transform.localEulerAngles.y < 360 - yAxix_value)
                    {
                        Debug.Log(transform.localEulerAngles.x);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                        //actionsPerformed = true;
                    }
                }
                else if ((xAxis && transform.localEulerAngles.x < 360 - xAxis_value-10 )&& !yAxis)
                {
                    if (transform.localEulerAngles.x >= xAxis_value)
                    {
                        Debug.Log(transform.localEulerAngles.x);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                    }
                }
                else if ((yAxis && transform.localEulerAngles.y < 360-xAxis_value-10) && !xAxis)
                {
                    if (transform.localEulerAngles.y >= yAxix_value)
                    {
                        Debug.Log(transform.localEulerAngles.x);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                    }
                }
            }
            else if(t_lessthan)
            {
                if (xAxis && yAxis)
                {
                    if (transform.localEulerAngles.x <= xAxis_value || transform.localEulerAngles.y <= yAxix_value)
                    {
                        Debug.Log(transform.localEulerAngles.x);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                        //actionsPerformed = true;
                    }
                }
                else if (xAxis && !yAxis)
                {
                    if (transform.localEulerAngles.x <= xAxis_value || transform.localEulerAngles.x > 360 + xAxis_value-10)
                    {
                        Debug.Log(transform.localEulerAngles.x);//|| transform.localEulerAngles.x < 360-xAxis_value);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                    }
                }
                else if (yAxis && !xAxis)
                {
                    if (transform.localEulerAngles.y <= yAxix_value || transform.localEulerAngles.y > 360 + yAxix_value-10)
                    {
                        Debug.Log(transform.localEulerAngles.x);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                    }
                }
            }
            // Need to change tomorrow
            else if(t_both)
            {
                if(xAxis && yAxis)
                {
                    if((transform.localEulerAngles.x >= xAxis_value && transform.localEulerAngles.x < 360-xAxis_value-10 || transform.localEulerAngles.x <= xMin && transform.localEulerAngles.x > 360 + int.MinValue - 10) && (transform.localEulerAngles.y >= yAxix_value && transform.localEulerAngles.y >  360-yAxix_value-10 || transform.localEulerAngles.y <= yMin && transform.localEulerAngles.y > 360 + yMin -10))
                    {
                        Debug.Log(transform.localEulerAngles.x);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                    }
                }
                else if(xAxis && !yAxis)
                {
                    if(transform.localEulerAngles.x >= xAxis_value && transform.localEulerAngles.x > 360-xAxis_value-10 || transform.localEulerAngles.x <=xMin && transform.localEulerAngles.x < 360+xMin-10)
                    {
                        Debug.Log(transform.localEulerAngles.x);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                    }
                }
                else if(yAxis && !xAxis)
                {
                    if(transform.localEulerAngles.y >= yAxix_value && transform.localEulerAngles.y < 360-yAxix_value-10 || transform.localEulerAngles.y <= yMin && transform.localEulerAngles.y > 360+yMin-10)
                    {
                        Debug.Log(transform.localEulerAngles.x);
                        marginCrossed = true;
                        foreach (ActionPerformer a in onMarginCrossed)
                        {
                            Debug.Log("On Trigger Entered Perform");
                            a.PerfromAction();
                        }
                    }
                }
            }
            
        }
    }
}
