using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;

public class Vierwer3D_UIControllerIntro : MonoBehaviour
{

    public TextMeshProUGUI header;
    public TextMeshProUGUI description;

    public GameObject nextButton, backButton;
    [Header("For selecting Items")]
    public GameObject nextButtonItem, backButtonItem;
    private static Vierwer3D_UIControllerIntro _myInstance;

    public static Vierwer3D_UIControllerIntro MyInstance
    {
        get => _myInstance;
    }


    [Serializable]
    public struct viewerParams
    {
        public GameObject prefab;
        public string Heading;
        public string Instruction;
    }

    public List<viewerParams> viewerParamsList;
    [Header("Panels")]
    public List<GameObject> panelArray;
    [Header("3D Buttons")]
    public List<GameObject> buttons3D;
    int currentActivityIndex;
    int currentItemIndex;
    private void Awake()
    {
        if (_myInstance == null)
        {
            _myInstance = this;
        }
        else
        {
            Debug.Log("Myinstance is already existing" + this);
        }
    }
    void Start()
    {
        currentActivityIndex = 0;
        currentItemIndex = 0;
        buttons3D.Clear();
        //AddAll3DButtonsToList();
        AddButtonsFromPanel();
        backButtonItem.SetActive(false);

        selectItem(currentItemIndex);
        OnButtonClick(buttons3D[currentItemIndex].GetComponent<Button>());
    }
    void AddButtonsFromPanel()
    {
        foreach (GameObject panel in panelArray)
        {
            foreach (Transform Row in panel.transform)
            {
                foreach (Transform button in Row)
                {
                    if (button.tag == "buttons3D")
                    {
                        //only active buttons are taken
                        /*Keep the buttons active only if hey are used*/
                        if (button.gameObject.activeSelf)
                        {
                            if (!buttons3D.Contains(button.gameObject)) buttons3D.Add(button.gameObject);
                        }
                    }
                }
            }
        }
    }
    void AddAll3DButtonsToList()
    {
        if (buttons3D == null)
        {
            buttons3D = new List<GameObject>();
        }
        buttons3D.AddRange(GameObject.FindGameObjectsWithTag("buttons3D"));
        buttons3D = buttons3D.Distinct().ToList();
    }
    void AddActive3DButtonsToList()
    {
        if (buttons3D == null)
        {
            buttons3D = new List<GameObject>();
        }
        else
        {
            buttons3D.Clear();
        }

        buttons3D.AddRange(GameObject.FindGameObjectsWithTag("buttons3D"));
    }

    private GameObject[] FindGameObjectsWithTagIncludingInactive(string tag)
    {
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        System.Collections.Generic.List<GameObject> objectsWithTag = new System.Collections.Generic.List<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            if (obj.CompareTag(tag))
            {
                objectsWithTag.Add(obj);
            }
        }

        return objectsWithTag.ToArray();
    }
    public void selectItem(int itemNo)
    {
        /* foreach(viewerParams viewerparam in viewerParamsList)
         {
             if(viewerparam.Heading==viewerParamsList[itemNo].Heading)
             {
                 viewerparam.prefab.SetActive(true);

                 header.text = viewerparam.Heading;

                 description.text = viewerparam.Instruction;
             }
             else
             {
                 viewerparam.prefab.SetActive(false);
             }
         }*/
        print("Select Item Called:");
        for (int i = 0; i < viewerParamsList.Count; i++)
        {
            if (i == itemNo)
            {
                viewerParamsList[i].prefab.SetActive(true);

                header.text = viewerParamsList[i].Heading;

                description.text = viewerParamsList[i].Instruction;
                VoiceController1.Instance.StartSpeaking(description.text);
            }
            else
            {
                viewerParamsList[i].prefab.SetActive(false);
            }
        }

        currentItemIndex = itemNo;
    }

    public void activateNextPanel()
    {
        currentActivityIndex++;

        if (currentActivityIndex >= panelArray.Count)
        {
            currentActivityIndex = 0;
            backButton.SetActive(false);
        }
        else
        {
            backButton.SetActive(true);
            nextButton.SetActive(true);
        }
        activateOnePanel(currentActivityIndex);

        if (currentActivityIndex == panelArray.Count - 1)
        {
            nextButton.SetActive(false);
        }
    }

    public void activatePreviousPanel()
    {
        currentActivityIndex--;

        if (currentActivityIndex <= 0)
        {
            currentActivityIndex = 0;
            backButton.SetActive(false);
            nextButton.SetActive(true);
        }
        else
        {
            nextButton.SetActive(true);
        }

        activateOnePanel(currentActivityIndex);
    }
    int cnt;
    void activateOnePanel(int index)
    {
        for (int i = 0; i < panelArray.Count; i++)
        {
            if (index == i)
            {
                panelArray[i].SetActive(true);
            }
            else
            {

                panelArray[i].SetActive(false);
            }
        }
        //AddAll3DButtonsToList();

    }

    public void OnButtonClick(Button button)
    {
        Color textColor = Color.black;
        textColor.a = 0.5f; // Change the alpha value to adjust transparency

        Color imageColor = Color.white;
        imageColor.a = 0;

        foreach (GameObject b in buttons3D)
        {
            if (b == button.gameObject)
            {
                b.GetComponent<Image>().color = Color.white;
                b.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.black;
            }
            else
            {
                b.GetComponent<Image>().color = imageColor;
                b.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = textColor;
            }
        }
        //ColorBlock colorBlock = button.colors;
        //colorBlock.normalColor = newColor;
        //button.colors = colorBlock;
    }

    public void activateNextItem()
    {
        currentItemIndex++;

        if (currentItemIndex == 1)
        {
            backButtonItem.SetActive(true);
        }

        if (currentItemIndex >= viewerParamsList.Count - 1)
        {
            //currentItemIndex = 0;
            //backButtonItem.SetActive(false);
            nextButtonItem.SetActive(false);
        }
        else
        {
            backButtonItem.SetActive(true);
            nextButtonItem.SetActive(true);
        }
        if (currentItemIndex == buttons3D.Count - 1)//viewerParamsList.Count - 1)
        {
            nextButtonItem.SetActive(false);
        }
        selectItem(currentItemIndex);
        if (panelArray.IndexOf(buttons3D[currentItemIndex].transform.parent.parent.gameObject) != currentActivityIndex)
        {
            activateNextPanel();
        }
        if (buttons3D[currentItemIndex].activeSelf)
        {
            OnButtonClick(buttons3D[currentItemIndex].GetComponent<Button>());
        }

        print("Siblling Index:" + panelArray.IndexOf(buttons3D[currentItemIndex].transform.parent.parent.gameObject));
    }

    public void activatePreviousItem()
    {
        currentItemIndex--;

        if (currentItemIndex <= 0)
        {
            currentItemIndex = 0;
            backButtonItem.SetActive(false);
            nextButtonItem.SetActive(true);
        }
        else
        {
            nextButtonItem.SetActive(true);
        }
        selectItem(currentItemIndex);
        if (panelArray.IndexOf(buttons3D[currentItemIndex].transform.parent.parent.gameObject) != currentActivityIndex)
        {
            activatePreviousPanel();
        }
        if (buttons3D[currentItemIndex].activeSelf)
        {
            OnButtonClick(buttons3D[currentItemIndex].GetComponent<Button>());
        }
        //OnButtonClick(buttons3D[currentItemIndex].GetComponent<Button>());
        print("Siblling Index:" + panelArray.IndexOf(buttons3D[currentItemIndex].transform.parent.parent.gameObject));
    }
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {

    }
}
