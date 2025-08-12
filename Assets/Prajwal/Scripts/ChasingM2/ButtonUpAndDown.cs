using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonUpAndDown : MonoBehaviour
{

    [SerializeField] private bool objectCollided = false;

    [SerializeField] private bool buttonShouldComeOut = false;
    private bool buttonIn = false;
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
    //[SerializeField]
    //private bool actionsPerformed = false;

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


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "UI Trigger")
        {
            currentObjectPosition = transform.localPosition;

            if (buttonShouldGoIn && buttonIn==false)
            {

                Vector3 pos = transform.parent.TransformPoint(destination);
                StartCoroutine(TranslateSmoothly(currentObjectPosition, destination,true));
            


            }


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

            if (buttonShouldComeOut&& buttonIn)
            {

                StartCoroutine(TranslateSmoothly(destination, currentObjectPosition,false));
            }

            else if (!buttonShouldComeOut)
            {

                if (objectCollided && colliderActionAvaiolable)// && !actionsPerformed)

                {

                    foreach (ActionPerformer a in onObjectCollided)

                    {

                        Debug.Log("On Trigger Entered Perform");

                        a.PerfromAction();

                    }
                    objectCollided = false;
                    //actionsPerformed = true;

                }



            }
            else if (buttonShouldGoIn || !buttonShouldGoIn)
            {

                if (objectCollided && colliderActionAvaiolable)// && !actionsPerformed)

                {

                    foreach (ActionPerformer a in onObjectCollided)

                    {

                        Debug.Log("On Trigger Entered Perform");

                        a.PerfromAction();

                    }
                    objectCollided = false;
                    //actionsPerformed = true;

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


    private IEnumerator TranslateSmoothly(Vector3 curr, Vector3 dest,bool buttonInState)
    {
        if(buttonInState==true   )
        {
            buttonIn = true;
        }

        while (elapsedTime < translationTime)
        {
            float t = elapsedTime / translationTime;
            transform.localPosition = Vector3.Lerp(curr, dest, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final local position is accurate
        transform.localPosition = dest;
        if (buttonInState==false)
        {
            buttonIn = false;
            objectCollided = false;
        }
        if(buttonInState==false)
        {
            foreach (ActionPerformer a in onObjectCollided)

            {

                Debug.Log("On Trigger Entered Perform");

                a.PerfromAction();

            }
        }
    }
}
