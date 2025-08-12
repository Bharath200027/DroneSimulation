using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleControl : MonoBehaviour
{
    public Animator toggleAnimtor;
    bool toggleBool;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleAnim()
    {
        toggleBool = !toggleBool;
        toggleAnimtor.SetBool("MoveRight", toggleBool);
    }
}
