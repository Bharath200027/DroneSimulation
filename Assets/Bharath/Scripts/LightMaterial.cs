using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightMaterial : MonoBehaviour
{
    public GameObject lightIndicator;
    public Material yellowMaterial;
    public Material redMaterial;
    public MeshRenderer rend;
    public MeshRenderer rend1;
    public MeshRenderer rend2;
    private double lastInterval;

    private bool startTime = false;
    private float timer = 0f;
   [SerializeField] private float waitTimer = 3.0f;
    [SerializeField] private float targetTime = 6.0f;
    // Start is called before the first frame update
    void Start()
    {
        
        rend = lightIndicator.GetComponent<MeshRenderer>();
        lastInterval = Time.realtimeSinceStartup;
        
    }

    IEnumerator Seconds()
    {
        yield return new WaitForSeconds(30.0f);
        Material[] materials = rend1.materials;
        materials[0] = yellowMaterial;
        materials[0].color = Color.yellow;
        rend.materials = materials;
        yield return new WaitForSeconds(30.0f);
        materials = rend2.materials;
        materials[0] = redMaterial;
        materials[0].color = Color.red;
        rend.materials = materials;
        

    }

    // Update is called once per frame
    void Update()
    {
       
        try
        {
            float timeNow = Time.realtimeSinceStartup;
            if (timeNow >= lastInterval + waitTimer)
            {
                StartCoroutine(Seconds());
                lastInterval = timeNow;
            }
        }
        catch
        {

        }
    }
}
