using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     To highlight and deHighlight gameobject on Interaction.
public class HighlighterAction : ActionPerformer
{
    [SerializeField]
    private FieldsForHighlightAction[] fieldsForHighlightAction = new FieldsForHighlightAction[1];
    public float delayTime;

    private void Start()
    {
        foreach(FieldsForHighlightAction fh in fieldsForHighlightAction)
        {
            if (!fh._isHighlight && fh._objectTohighlight != null)
            {
                fh.oldMaterials = fh._objectTohighlight.GetComponent<Renderer>().materials;
            }

            fh.newMaterials = null;
        }
        
    }
    public void HighlightGameObject(FieldsForHighlightAction fh)
    {
        //It will have one more Material so
        fh.newMaterials = new Material[1];

        fh.newMaterials[0] = fh.highlightMaterial;
        fh._objectTohighlight.GetComponent<Renderer>().materials = fh.newMaterials;
        
    }
    public void DeHighlightGameObject(FieldsForHighlightAction fh)
    {
        fh._objectTohighlight.GetComponent<Renderer>().materials = fh.oldMaterials;
     }

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(Helper, delayTime));
    }

    private void Helper()
    {
        foreach (FieldsForHighlightAction fh in fieldsForHighlightAction)
        {
            if (fh._isHighlight)
            {
                HighlightGameObject(fh);
            }

            else
            {
                DeHighlightGameObject(fh);
            }
        }
    }

    public void SetValue(FieldsForHighlightAction[] obj)
    {
        fieldsForHighlightAction = obj;
    }
}
[Serializable]
public class FieldsForHighlightAction
{
    public GameObject _objectTohighlight;
    public bool _isHighlight;
    public Material highlightMaterial;
    [HideInInspector]
    public Material[] oldMaterials;
    [HideInInspector]
    public Material[] newMaterials;
}