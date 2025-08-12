using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsectChangeOnButtonPress : MonoBehaviour
{

    private bool isEnabled;
    public GameObject[] gameObjects;
    public Condition[] conditionsTobeChange;
   

    void Update()
    {
        if(isEnabled && InputBridge.Instance.AButtonDown)
        {
            for(int i  = 0; i < gameObjects.Length - 1; i++)
            {
                if(gameObjects[i].activeInHierarchy)
                {
                    gameObjects[i].SetActive(false);
                    StepController.SetCondition(conditionsTobeChange[i], true);
                    gameObjects[i + 1].SetActive(true);
                    break;
                }
                
            }
        }
    }


    public void SetEnableStatus(bool b)
    {
        isEnabled = b;
    }
}
