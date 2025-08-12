using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
public class ArmAndDisArm : MonoBehaviour
{
    public bool arm;

    public GameObject Armbutton;
    public Material firstMaterial;
    public Material alternateMaterial;

    public PropellerRotate[] propellerRotateArray;
    public SubmarineDroneSimulation submarineDroneSimulation_script;
    // Start is called before the first frame update
    void Start()
    {
        //firstMaterial = Armbutton.GetComponent<Renderer>().material;
    }

    public void ArmAndDisarmtoggle()
    {
        submarineDroneSimulation_script.enabled = arm;
        togglePropellerRotscripts(arm);
        if(arm)
        {
            Armbutton.GetComponent<Renderer>().material = alternateMaterial;
        }
        else
        {
            Armbutton.GetComponent<Renderer>().material = firstMaterial;
            //submarineDroneSimulation_script.enabled = arm;
        }
        arm = !arm;
    }

    void togglePropellerRotscripts(bool en)
    {
        foreach(PropellerRotate propellerRotate in propellerRotateArray)
        {
            propellerRotate.enabled = en;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
