using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HolosuitDisable : MonoBehaviour
{
    [SerializeField]
    GameObject[] go;
    private bool isEnable = false;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            foreach(GameObject g in go)
            {
                g.SetActive(isEnable);
            }
            isEnable = !isEnable;
        }
    }
}
