using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    [SerializeField]private GameObject component;
   // [SerializeField]private GameObject batteryContainer;
    // Start is called before the first frame update
    public void OnTriggerEnter(Collider other)
    {
        if(this.tag == "Trigger" && other.tag == "component")
        {
            Destroy(other.gameObject);
            component.SetActive(true);

        }
        Destroy(other.gameObject);
        component.SetActive(true);
    }
}
