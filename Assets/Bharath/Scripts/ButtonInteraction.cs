using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using BNG;
using UnityEngine.UI;

public class ButtonInteraction : MonoBehaviour
{
    [SerializeField] bool buttonPressed = false;
    public float MinLocalY = 0.25f;
    public float MaxLocaly = 0.55f;
    public float MinLocalX = 1f;
    public float MaxLocalX = 1f;
    public float pressValue = 0.1f;
    public float pressLimit = 0.0025f;
   // private ConfigurableJoint joint;
   // [SerializeField] public GameObject drone;

    private Vector3 _startPos;


    List<Grabber> grabbers = new List<Grabber>();
    // [SerializeField] GameObject enableDirection;
    [SerializeField] UnityEvent onClickEvent;

    public void Start()
    {

        _startPos = transform.localPosition;
       // joint = GetComponent<ConfigurableJoint>();
    }

    public void Update()
    {
        
        
    }

   

    public bool isButtonPressed()
    {
        return buttonPressed;
    }

    void OnTriggerEnter(Collider other)
    {
        // Check Grabber
        Grabber grab = other.GetComponent<Grabber>();
        if(other.tag == "Player")
        {
            Debug.Log("The grabber is :-" + other.name);
            onClickEventInvoke();
        }
        if (grab != null)
        {
            if (grabbers == null)
            {
                grabbers = new List<Grabber>();
            }

            if (!grabbers.Contains(grab))
            {
                grabbers.Add(grab);
            }
        }
    }


    void OnTriggerExit(Collider other)
    {
        Grabber grab = other.GetComponent<Grabber>();
        if (grab != null)
        {
            if (grabbers.Contains(grab))
            {
                grabbers.Remove(grab);
            }
        }
    }

    

   


        public void onClickEventInvoke()
    {
        buttonPressed = true;
        isButtonPressed();
    }


}
