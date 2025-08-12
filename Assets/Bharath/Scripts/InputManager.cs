using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    Vector3 moveInput;
    public float xAxis, yAxis, zAxis;

    // Start is called before the first frame update
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector3>();
    }
    void HandleInput()
    {
       xAxis =  moveInput.x;
       yAxis =  moveInput.y;
       zAxis =  moveInput.z;
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
    }
}
