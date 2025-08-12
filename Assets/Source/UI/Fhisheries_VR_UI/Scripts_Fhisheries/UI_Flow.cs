using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Accessibility;
using UnityEditor;

public class UI_Flow : MonoBehaviour
{
    [SerializeField] RectTransform LoadingImage;
    // Start is called before the first frame update

    [SerializeField] private Button[] Buttons;
    [SerializeField] private GameObject[] Pages;
    [SerializeField] private GameObject[] InitialPagestobeactive;
    [SerializeField] private GameObject[] InitialPagestobehidden;
    [SerializeField] GameObject LoadingProgressScreen;
    [SerializeField] Image LoadingFill;
    [SerializeField] TextMeshProUGUI ProgressorValue;
    void Start()
    {
       
        foreach (GameObject i in InitialPagestobeactive)
        {
            i.SetActive(true);
        }
        foreach (GameObject i in InitialPagestobehidden)
        {
            i.SetActive(false);
        }
        LoadScreen();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void pageHide(GameObject pageHide)
    {
        pageHide.SetActive(false);
    }
    public void pageShow(GameObject pageShow)
    {
        pageShow.SetActive(true);
    }
    public void LoadScreen()
    {
        try
        {
            LoadingImage.DORotate(new Vector3(0f, 0f, -360f), 0.5f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Restart).SetEase(Ease.Linear);
        }
        catch
        {
            Debug.Log("Loading Image not set");
        }
    }
    public void clearInputField(TMP_InputField tMP_InputField)
    {
        tMP_InputField.text=string.Empty;
    }
    public void Selected_Button(int module)
    {
        for (int i = 0; i < Buttons.Length; i++)
        {
            if (module == i)
            {
                Buttons[i].gameObject.GetComponent<Image>().enabled = true;
                Buttons[i].gameObject.GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
                Pages[i].SetActive(true);
            }
            else
            {
                Buttons[i].gameObject.GetComponent<Image>().enabled = false;
                Buttons[i].gameObject.GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
                Pages[i].SetActive(false);
            }
        }
    }
    public void LoadSceneID(int sceneId)
    {
        StartCoroutine(LoadSceneAsync(sceneId));
    }
    public IEnumerator LoadSceneAsync(int sceneId)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);
        LoadingProgressScreen.SetActive(true);
        while (!operation.isDone)
        {
            float progressValue = Mathf.Clamp01(operation.progress / 0.9f);
            LoadingFill.fillAmount = progressValue;
            ProgressorValue.text = (LoadingFill.fillAmount * 100f).ToString();
            if (operation.isDone)
            {
                LoadingProgressScreen.SetActive(false);
            }
            yield return null;
        }
    }

    public static void QuitEditor()
    {
     #if UNITY_EDITOR
     EditorApplication.isPlaying = false;

     #else
     Application.Quit();

     #endif
    }
}
