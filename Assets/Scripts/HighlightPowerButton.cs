using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HighlightPowerButton : MonoBehaviour
{
    // Start is called before the first frame update
    private void Start()
    {
        transform.gameObject.GetComponent<Image>().color = Color.green;
    }
}
