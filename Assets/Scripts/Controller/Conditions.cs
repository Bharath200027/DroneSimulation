using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor;



[Serializable]
public class Condition
{
    public ConditionDescription description;
    public bool isSatisfied;
}


// Summary:
//     Condition Descriptions.
//     *****************************************************************
//     Add Different Condition Names Which You will need in your project
//     *****************************************************************
[Serializable]
public enum ConditionDescription
{
    Is_BatteryInstalled,
    Is_ConnectorsConnected,
    Is_beepSoundPlayed,
    Is_ChargeBatteryDisplayed,
    mainsCableConnected,
    batteryConnectorConnected,
    voltage15Displayed,
    connectedBalanceConnectors
}
