using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
using UnityEngine.Events;

public class PointLight : MonoBehaviour
{
    [SerializeField] GameObject lightSource;
    

    // Start is called before the first frame update
    void Start()
    {
        lightSource.gameObject.SetActive(true);    
    }


    public void OnEnable()
    {
        lightSource.gameObject.SetActive(true);
    }

    public void OnDisable()
    {
        lightSource.gameObject.SetActive(false);
    }






    // Update is called once per frame
    void Update()
    {
       
    }
}
