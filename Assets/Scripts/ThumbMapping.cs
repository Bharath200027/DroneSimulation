using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThumbMapping : MonoBehaviour
{

    public Transform thumb;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void LateUpdate()
    {
        transform.localRotation=thumb.transform.localRotation;
    }
}
