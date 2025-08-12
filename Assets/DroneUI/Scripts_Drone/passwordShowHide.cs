using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using System;
using TMPro;
public class passwordShowHide : MonoBehaviour
{
    [SerializeField] private Toggle toggle;
    [SerializeField] private GameObject Background;
    public void ShowHidePassword(TMP_InputField inputField)
    {

        if (!toggle.isOn)
        {
            Background.SetActive(true);
            inputField.contentType = TMP_InputField.ContentType.Standard;
            inputField.text = inputField.text + " ";
            inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
        }


        else
        {
            Background.SetActive(false);
            inputField.contentType = TMP_InputField.ContentType.Password;
            inputField.text = inputField.text + " ";
            inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
        }

    }
}
