using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class VolumeControl : MonoBehaviour
{
    public TextMeshProUGUI volumerate;

    public int i = 0;



    // Start is called before the first frame update
    void Start()
    {
        volumerate.text = i.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }
    

    public void IncreaseVolume()
    {
        
        if (i >= 0 && i<5)
        {
            ++i;
            volumerate.text = i.ToString();
        }
    }

    public void DecreaseVolume()
    {
        print("down");
        if (i > 0 && i <= 5)
        {
            i--;
            volumerate.text = i.ToString();
        }
    }

}
