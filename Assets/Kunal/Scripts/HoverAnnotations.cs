using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverAnnotations : MonoBehaviour
{

    public GameObject annotations;

    // Start is called before the first frame update
    void Start()
    {
        annotations.SetActive(false);
    }

    public void OnMouseOver()
    {
        annotations.SetActive(true);
    }

    public void OnMouseExit()
    {
        annotations.SetActive(false);
    }
}
