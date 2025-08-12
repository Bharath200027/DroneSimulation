using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;



public class DetectChangeInText : MonoBehaviour
{
    TextMeshProUGUI textMeshProUGUI;
    // Start is called before the first frame update
    void Start()
    {
        textMeshProUGUI = gameObject.GetComponent<TextMeshProUGUI>();
        GetComponent<LocalizeStringEvent>().OnUpdateString.AddListener(SetParentSizeDelta);
    }

    void SetParentSizeDelta(string text)
    {
        //RectTransform rt= transform.parent.GetComponent<RectTransform>();

        //float width= textMeshProUGUI.preferredWidth;

        //Vector2 sizeDelta=rt.sizeDelta;

        //sizeDelta.x =width; 
        //rt.sizeDelta =sizeDelta;
        VoiceController1.Instance.StartSpeaking(text);

    }// Update is called once per frame
    void Update()
    {
        
    }
}
