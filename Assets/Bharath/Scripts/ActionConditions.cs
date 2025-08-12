using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor;



[Serializable]
public class Conditions
{
    public ConditionsDescription description;
    public bool isSatisfied;
}


// Summary:
//     Condition Descriptions.
//     *****************************************************************
//     Add Different Condition Names Which You will need in your project
//     *****************************************************************
[Serializable]
public enum ConditionsDescription
{
    sideKnobs,
    sliderSwitch,
    pressurePlate,
    batteryCompartment,
    sdCardSocket,
    tetherWinderConnector,
    controllerButton1,
    controllerButton2,
    controllerButton3,
    phoneCase

}
