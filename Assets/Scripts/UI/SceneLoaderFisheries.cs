using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoaderFisheries : MonoBehaviour
{
    int loadIndex = -1;
    public float sceneDelay = 27.5f;

    public GameObject zoneMarker;

    public Image blackOutCanvas;

    // Start is called before the first frame update
    void Start()
    {
        if(SceneManager.GetActiveScene().buildIndex == 6)
        {
            LoadWithDelay(0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetLoadIndex(int sceneIndex)
    {
        loadIndex = sceneIndex;
    }

    public void LoadModule(int sceneIndex)
    {
        if(sceneIndex != -1)
        {
            SceneManager.LoadScene(sceneIndex);
        }
        else
        {
            SceneManager.LoadScene(loadIndex);
        }
    }

    public void LoadWithDelay(int sceneIndex)
    {
        StartCoroutine(DelayLoad(sceneIndex));
    }

    IEnumerator fadeVision(float fadeTime = 1f)
    {
        float delTime = 0f;
        while(true)
        {
            yield return new WaitForEndOfFrame();
            delTime += Time.deltaTime;
            Color temp = blackOutCanvas.color;
            temp.a = Mathf.Lerp(0, 255, delTime / fadeTime);
            blackOutCanvas.color = temp;
            if (delTime >= fadeTime)
                break;
        }
        StopCoroutine(fadeVision());
    }

    IEnumerator DelayLoad(int sceneIndex)
    {
        yield return new WaitForSeconds(sceneDelay/* - 2.5f*/);
        //if(blackOutCanvas!= null)
        //{
        //    StartCoroutine(fadeVision(2.5f));
        //}
        yield return new WaitForSeconds(2f);
        LoadModule(sceneIndex);
        StopAllCoroutines();
    }

    public void CloseApplication()
    {
        Debug.Log("closing application");
        Application.Quit();
    }
}
