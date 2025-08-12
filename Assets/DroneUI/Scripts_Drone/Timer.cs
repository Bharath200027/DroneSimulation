using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class Timer : MonoBehaviour
{
    [SerializeField] float totalTime ; // Total time for the timer (in seconds)
    [SerializeField] Button ResendOTPButton;
    [SerializeField] TextMeshProUGUI TimerText;
    private float currentTime; // Current time for the timer
    
    void Start()
    {
        ResendOTPButton = GetComponent<Button>();
        currentTime = 0;
        ResendOTPButton.enabled = false;
        ResendOTPButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color32(102, 102, 102, 255);
        ResendOTPButton.GetComponentInChildren<RawImage>().color = new Color32(102, 102, 102, 255);
        // text.color = 
        //   image.color= new Color32(102, 102, 102, 255); 

    }
    public void setTimer()
    {
        currentTime = totalTime;
    }
    // Update is called once per frame
    void Update()
    {
        currentTime -= Time.deltaTime;
        if (currentTime <= 0f)
        {
           currentTime = 0f;
           ResendOTPButton.enabled = true;
           ResendOTPButton.GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
           ResendOTPButton.GetComponentInChildren<RawImage>().color = Color.white;
            // Timer has reached 0, do something here (e.g., end the game, trigger an event)
        }
        else
        {
            ResendOTPButton.enabled = false;
            ResendOTPButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color32(102, 102, 102, 255);
            ResendOTPButton.GetComponentInChildren<RawImage>().color = new Color32(102, 102, 102, 255);
        }
        TimerText.text = FormatTime(currentTime);
    }
    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        return string.Format("( "+"{0:00}:{1:00}"+" )"+"s", minutes, seconds);
    }
    
}
