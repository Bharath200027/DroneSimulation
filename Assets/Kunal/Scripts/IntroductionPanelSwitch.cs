using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class IntroductionPanelSwitch : MonoBehaviour
{

    public TextMeshProUGUI header;
    public TextMeshProUGUI description;

    public GameObject nextButton, backButton;
    Vierwer3D_UIControllerIntro Vierwer3D_UIController_script;
    // Start is called before the first frame update
    void Start()
    {
        Vierwer3D_UIController_script = Vierwer3D_UIControllerIntro.MyInstance;
    }


    // Update is called once per frame
    void Update()
    {

    }
}
