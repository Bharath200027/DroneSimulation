using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SceneChange : MonoBehaviour
{
    public Condition condition;
    public UnityEvent uEvent;

    // Start is called before the first frame update
    void Start()
    {
        condition = new Condition();
        condition.description = ConditionDescription.Is_BatteryInstalled;
        condition.isSatisfied = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(InputBridge.Instance.AButtonDown && StepController.CheckCondition(condition))
        {
            uEvent.Invoke();
        }
    }
}
