using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     To active/deactive gameobject on Interaction.
public class GameObjectAction : ActionPerformer
{
    [SerializeField]
    private FieldsForGameObjectActions[] fieldsForGameObjectAction = new FieldsForGameObjectActions[1];
    public float delayTime;
    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
    }

    private void Helper()
    {
        foreach(FieldsForGameObjectActions fg in fieldsForGameObjectAction)
            fg._object.SetActive(fg.isActive);
    }

    public void SetValue(FieldsForGameObjectActions[] obj)
    {
        print("Set Value Gameobject action : " + obj.Length);
        fieldsForGameObjectAction = obj;
    }
}

[Serializable]
public class FieldsForGameObjectActions
{
    public GameObject _object;
    public bool isActive;
}

