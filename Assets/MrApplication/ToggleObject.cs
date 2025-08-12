using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;
using TMPro;

public class ToggleObject : MonoBehaviour
{
    public TMP_Text partNameText;
    public TMP_Text descriptionText;
    public GameObject[] objects;
    public string[] partsName;
    public string[] partsDescription;
    int currentindex;

    // Start is called before the first frame update
    void Start()
    {
        currentindex = 0;
        partNameText.text = partsName[currentindex];
    }

    // Update is called once per frame
    void Update()
    {
        if (InputBridge.Instance.XButtonDown || Input.GetKeyDown(KeyCode.T))
        {
            objects[currentindex].gameObject.SetActive(false);
            currentindex++;
            if (currentindex >= objects.Length)
            {
                currentindex = 0;
            }
            partNameText.text = partsName[currentindex];
            descriptionText.text = partsDescription[currentindex];
            objects[currentindex].gameObject.SetActive(true);
        }
    }
}
