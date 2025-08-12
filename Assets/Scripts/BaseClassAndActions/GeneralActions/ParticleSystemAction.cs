using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Summary:
//     To call change the rotation of gameobject on Interaction.
public class ParticleSystemAction : ActionPerformer
{
    [SerializeField]
    private ParticleSystem[] particleSystems;
    [SerializeField]
    private bool isEnabled;
    [SerializeField]
    private float delayTime;

    public override void PerfromAction()
    {
        StartCoroutine(new DelayHelper().ExecuteDelay(
            () =>
            {
                foreach (ParticleSystem p in particleSystems)
                {
                    if (isEnabled)
                        p.Play();
                    else
                        p.Stop();
                }
            }, delayTime));
        
    }
}
