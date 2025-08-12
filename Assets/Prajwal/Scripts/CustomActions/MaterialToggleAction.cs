using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialToggleAction : ActionPerformer
{
    [SerializeField]
    private FieldsForHighlightAction[] fieldsForHighlightAction = new FieldsForHighlightAction[1];
    public float delayTime;
    public override void PerfromAction()
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        foreach (FieldsForHighlightAction fh in fieldsForHighlightAction)
        {
            if (!fh._isHighlight && fh._objectTohighlight != null)
            {
                fh.oldMaterials = fh._objectTohighlight.GetComponent<Renderer>().materials;
            }

            fh.newMaterials = null;
        }
    }

    [Serializable]
    public class FieldsForHighlightAction
    {
        public GameObject _objectTohighlight;
        public bool _isHighlight;

        [HideInInspector]
        public Material[] oldMaterials;
        [HideInInspector]
        public Material[] newMaterials;
        public Material firsttMaterial;
        public Material alternateMaterial;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
