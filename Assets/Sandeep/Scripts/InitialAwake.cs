using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitialAwake : MonoBehaviour
{
    public CallActions call_actions;
    //public BasicActions basic_actions;
    void Start()
    {
        call_actions.PerfromAction();
        //basic_actions.PerfromAction();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
