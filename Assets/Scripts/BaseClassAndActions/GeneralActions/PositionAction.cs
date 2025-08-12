using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

// Summary:
//     To call change the position of gameobject on Interaction.
public class PositionAction : ActionPerformer
{

    [SerializeField]
    private FieldsForPositionAction[] fieldsForPositionAction = new FieldsForPositionAction[1];
    public float delayTime;

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
    }

    private void Helper()
    {
        foreach(FieldsForPositionAction fp in fieldsForPositionAction)
        {
            if (fp.isLocal)
            {
                if (fp.destination)
                {
                    fp.objToMove.localPosition = fp.destination.localPosition;
                }
                else
                {
                    fp.objToMove.localPosition = fp.toPosition;
                }
            }
            else
            {
                if (fp.destination)
                {
                    fp.objToMove.position = fp.destination.position;
                }
                else
                {
                    fp.objToMove.position = fp.toPosition;
                }
            }
        }
       
    }

    public void SetValue(FieldsForPositionAction[] obj)
    {
        fieldsForPositionAction = obj;
    }
}

[Serializable]
public class FieldsForPositionAction
{
    public Vector3 toPosition;
    public Transform objToMove;
    public Transform destination;
    public bool isLocal;
}
