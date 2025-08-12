using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DroneConnectionManager : MonoBehaviour
{

    [SerializeField]
    private ProgessTracker progressTracker;
    public int StepCount = 0;

    // Start is called before the first frame update
    void Start()
    {
        progressTracker.NotifyInstructor();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void stepmanager(int controllercount)
    {
        switch(controllercount)
        {
            case 1:
                break;
            case 2:
                break; 
            case 3:
                break;
            case 4:
                break;
        }
    }


}
