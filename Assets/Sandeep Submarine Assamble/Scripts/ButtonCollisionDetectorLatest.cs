using System.Collections;

using System.Collections.Generic;

using UnityEngine;

using DG.Tweening;

using UnityEngine.EventSystems;



public class ButtonCollisionDetectorLatest : MonoBehaviour

{

    [SerializeField] private bool objectCollided = false;

    [SerializeField] private bool buttonShouldComeOut = false;

    [SerializeField] private bool buttonShouldGoIn = false;

    [SerializeField] private Vector3 destination;

    public CharacterRole buttonType;
    private float elapsedTime = 0.0f;

    public float translationTime = 0.5f; // Time in seconds for translation
    public enum axis { x_axis, y_axis, z_axis }

    public axis selectAxis;
    public enum CharacterRole

    {

        tap, longPress, doubleTap, pressTwice

    }



    private bool startTime = false;



    [Header("For Long Press")]

    [SerializeField] private float targetTime = 3f;


    private float currentTime = 0f;

    [Header("For Double Tap")]

    [SerializeField] private float maxCollisionInterval = 2.0f;

    private float lastCollisionTime = -Mathf.Infinity;


    [SerializeField]

    private ActionPerformer[] onObjectCollided;
    [SerializeField]
    private bool colliderActionAvaiolable;
    [SerializeField]
    private bool actionsPerformed = false;

    private Vector3 currentObjectPosition;

    //for pressing twice

    int collision_cnt = 0;

    private void Start()

    {



        colliderActionAvaiolable = onObjectCollided.Length > 0 ? true : false;




    }

    private void Update()

    {

        if (startTime)

        {

            currentTime += Time.deltaTime;

            if (currentTime >= targetTime)

            {

                currentTime = targetTime;

                objectCollided = true;

                startTime = false;

            }

        }





        //if (objectCollided && colliderActionAvaiolable && !actionsPerformed)

        //{

        //    foreach (ActionPerformer a in onObjectCollided)

        //    {

        //        Debug.Log("On Trigger Entered Perform");

        //        a.PerfromAction();

        //    }

        //    actionsPerformed = true;

        //}

    }







    private void OnTriggerEnter(Collider other)

    {

        //Debug.Log(other.name);

        if (other.name == "UI Trigger")
        {
            currentObjectPosition = transform.localPosition;

            if (buttonShouldGoIn)
            {


                //Debug.Log(currentObjectPosition);
                //print("current pos:" + currentObjectPosition + name);
                //if (transform.parent != null)

                //{

                Vector3 pos = transform.parent.TransformPoint(destination);

                //Debug.Log(pos);

                //transform.DOMove(pos, 0.9f);

                StartCoroutine(TranslateSmoothly(currentObjectPosition, destination));
                //}

                //else

                //{

                //transform.DOMove(destination, 0.9f);

                //}


            }

            // transform.DOMoveZ(destination.z, 0.9f);

            //transform.position = destination;

            switch (buttonType)

            {

                case CharacterRole.tap:

                    objectCollided = true;

                    break;



                case CharacterRole.longPress:

                    startTime = true;

                    break;

                case CharacterRole.doubleTap:

                    if (Time.time - lastCollisionTime <= maxCollisionInterval)

                    {

                        objectCollided = true;

                    }

                    lastCollisionTime = Time.time;

                    break;



                case CharacterRole.pressTwice:

                    collision_cnt++;

                    if (collision_cnt >= 2)

                    {

                        objectCollided = true;

                    }

                    break;

            }

        }

    }

    private void OnTriggerExit(Collider other)

    {

        if ((other.name == "UI Trigger"))

        {

            if (buttonShouldComeOut)

            {

                if (objectCollided && colliderActionAvaiolable && !actionsPerformed)

                {

                    foreach (ActionPerformer a in onObjectCollided)

                    {

                        Debug.Log("On Trigger Entered Perform");

                        a.PerfromAction();

                    }

                    actionsPerformed = true;

                }

                //transform.DOMove(transform currentObjectPosition, 0.9f);

                //if (transform.parent != null)

                //{

                //    Vector3 pos = transform.parent.TransformPoint(currentObjectPosition);

                //    //Debug.Log(pos);

                //    transform.DOMove(pos, 0.9f);

                //}

                //else

                //{

                //    transform.DOMove(transform.TransformPoint(destination), 0.9f);

                //}
                StartCoroutine(TranslateSmoothly(destination, currentObjectPosition));
            }

            else if(!buttonShouldComeOut)
            {
                
                    if (objectCollided && colliderActionAvaiolable && !actionsPerformed)

                    {

                        foreach (ActionPerformer a in onObjectCollided)

                        {

                            Debug.Log("On Trigger Entered Perform");

                            a.PerfromAction();

                        }

                        actionsPerformed = true;

                    }

                    //transform.DOMove(transform currentObjectPosition, 0.9f);

                    //if (transform.parent != null)

                    //{

                    //    Vector3 pos = transform.parent.TransformPoint(currentObjectPosition);

                    //    //Debug.Log(pos);

                    //    transform.DOMove(pos, 0.9f);

                    //}

                    //else

                    //{

                    //    transform.DOMove(transform.TransformPoint(destination), 0.9f);

                    //}
                    //StartCoroutine(TranslateSmoothly(destination, currentObjectPosition));
                
            }
            else if(buttonShouldGoIn || !buttonShouldGoIn)
            {

                if (objectCollided && colliderActionAvaiolable && !actionsPerformed)

                {

                    foreach (ActionPerformer a in onObjectCollided)

                    {

                        Debug.Log("On Trigger Entered Perform");

                        a.PerfromAction();

                    }

                    actionsPerformed = true;

                }
            }

            switch (buttonType)

            {


                case CharacterRole.longPress:

                    startTime = false;

                    currentTime = 0f;

                    break;

            }

        }

    }


    private IEnumerator TranslateSmoothly(Vector3 curr, Vector3 dest)
    {
        while (elapsedTime < translationTime)
        {
            float t = elapsedTime / translationTime;
            transform.localPosition = Vector3.Lerp(curr, dest, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final local position is accurate
        transform.localPosition = dest;
    }
}

