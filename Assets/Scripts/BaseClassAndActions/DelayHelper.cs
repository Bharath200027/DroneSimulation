using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     To give delay before running some function.
public class DelayHelper : MonoBehaviour
{
    public IEnumerator ExecuteDelay(Action action, float time)
    {
        yield return new WaitForSeconds(time);
        action();
    }
}
