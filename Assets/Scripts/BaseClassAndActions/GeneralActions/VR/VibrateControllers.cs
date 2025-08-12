using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VibrateControllers : ActionPerformer
{
    [SerializeField]
    private float intensity = 0.5f;
    [SerializeField]
    private float duration = 1f;
    public override void PerfromAction()
    {
        InputBridge.Instance.GetRightController().SendHapticImpulse(1, intensity, duration);
        InputBridge.Instance.GetLeftController().SendHapticImpulse(1, intensity, duration);
    }
}
