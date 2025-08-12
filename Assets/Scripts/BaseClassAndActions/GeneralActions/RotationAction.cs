using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

// Summary:
//     To call change the rotation of gameobject on Interaction.
public class RotationAction : ActionPerformer
{
    [SerializeField]
    private FieldsForRotationAction[] fieldsForRotationAction = new FieldsForRotationAction[1];
    public float delayTime;


    public override void PerfromAction()
    {
       StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
    }

    private void Helper()
    {
        foreach(FieldsForRotationAction fr in fieldsForRotationAction)
        {
            if (!fr.isLocal)
            {
                if (fr.destination)
                {
                    fr.objToRotate.rotation = fr.destination.rotation;
                }
                else
                    fr.objToRotate.rotation = Quaternion.Euler(fr.toRotation);
            }
            else
            {
                if (fr.destination)
                {
                    fr.objToRotate.localRotation = fr.destination.localRotation;
                }
                else
                    fr.objToRotate.localRotation = Quaternion.Euler(fr.toRotation);
            }
        }
       
    }

    public void SetValue(FieldsForRotationAction[] obj)
    {
        fieldsForRotationAction = obj;
    }
}

[Serializable]
public class FieldsForRotationAction
{
    public Vector3 toRotation;
    public Transform objToRotate;
    public Transform destination;
    public bool isLocal;
}
