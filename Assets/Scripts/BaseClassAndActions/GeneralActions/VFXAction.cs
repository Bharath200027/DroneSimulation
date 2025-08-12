using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
public class VFXAction : MonoBehaviour
{
    [SerializeField]
    private VisualEffect vfxAsset;
    [SerializeField]
    private int[] respAngles;
    [SerializeField]
    private float[] playRate;
    [SerializeField]
    private Transform objTransform;


    public void OnSnapChangeAction()
    {
        float yAngle = objTransform.localRotation.eulerAngles.y;
        Debug.Log("Angle :" + yAngle);
        for(int i = 0; i < respAngles.Length; i++)
        {
            if(respAngles[i] <= yAngle + 1 && respAngles[i] >= yAngle - 1)
            {
                vfxAsset.playRate = playRate[i];
            }
        }
    }

}
