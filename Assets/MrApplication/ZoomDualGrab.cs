using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;

public class ZoomDualGrab : GrabbableEvents
{

  
    [SerializeField] private float maxScale = 2.0f;      // Maximum scale limit
    [SerializeField] private float minScale = 0.5f;      // Minimum scale limit


    public Grabbable s_grabbable;
    float previousDistance;
    public List<Grabber> grabbers;
    public float scaleFactor=2;
    // Start is called before the first frame update
    void Start()
    {
        s_grabbable = GetComponent<Grabbable>();
        print("PREV DISTANCE:"+previousDistance);
        grabbers = new List<Grabber>();
        //previousDistance = 0.1F;
        minScale = transform.localScale.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (s_grabbable.BeingHeldWithTwoHands)
        {
            grabbers = s_grabbable.HeldByGrabbers;

            float currDistance = Vector3.Distance(grabbers[0].transform.position, grabbers[1].transform.position);
            print("CURRENT DISTANCE:" + currDistance);
            //if (previousDistance != 0)
            //{
            if (previousDistance != 0)
            {
                float distanceDifference = currDistance - previousDistance;
                float scaleAmount = distanceDifference * scaleFactor;

                Vector3 targetScale = transform.localScale + new Vector3(scaleAmount, scaleAmount, scaleAmount);
                targetScale = Vector3.Max(Vector3.Min(targetScale, Vector3.one * maxScale), Vector3.one * minScale);

                transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 10f);
            }

            previousDistance = currDistance;
            //}
        }
        else
        {
            previousDistance = 0;
        }
    }

    
}
