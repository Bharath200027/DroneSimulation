using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SoundManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle Mute;
    Transform child;
    static public float Volume;
    void Start()
    {
      child = Mute.transform.Find("Background");

        if (!PlayerPrefs.HasKey("musicVolume")) 
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            Load();
        }
        else
        {
            Load();
        }
        Volume=volumeSlider.value;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeVolume()
    {
        if (volumeSlider.value == 0f)
        {
            Mute.isOn = true;
            child.gameObject.SetActive(false);
            volumeSlider.value = 0f;
        }
        else
        {
            Mute.isOn = false;
            child.gameObject.SetActive(true);
        }
        AudioListener.volume= volumeSlider.value;
        Save();
    }
    private void Load()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("musicVolume");
    }
    private void Save()
    {
        PlayerPrefs.SetFloat("musicVolume",volumeSlider.value);
    }
}
