using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Outline1))]
public class ChangeOutline : MonoBehaviour
{
    private Outline1 getOutline;
    private float alpha;
    private float r;
    private float g;
    private float b;
    private float duration = 1.0f;
    private Vector3 scaleChange; 

    // Start is called before the first frame update
    void Awake()
    {
        getOutline = gameObject.GetComponent<Outline1>();

        getOutline.OutlineMode = Outline1.Mode.OutlineAll;
        getOutline.OutlineColor = Color.yellow;
        getOutline.OutlineWidth = 8f;

        //scaleChange = new Vector3(-0.001f, -0.001f, -0.001f); 
    }

    // Update is called once per frame
    void Update()
    {
        //Lerping the alpha of the outline color
        float lerp = Mathf.PingPong(Time.time, duration) / duration;
        getOutline.OutlineColor = new Color(getOutline.OutlineColor.r, getOutline.OutlineColor.g, getOutline.OutlineColor.b, lerp);

    }

    private void OnDestroy()
    {
        Destroy(getOutline);
    }
}
