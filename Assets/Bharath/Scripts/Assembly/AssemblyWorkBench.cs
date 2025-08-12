using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssemblyWorkBench : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]List<GameObject> objectsToAttach;
    [SerializeField]List<Vector3> spawnAxis;
    [SerializeField] float spawnOffset =0.2f;


    int spawnIndex = 0;
    List<GameObject> objectClones;
    void Start()
    {
        foreach(GameObject obj in objectsToAttach)
        {
            objectClones.Add(Instantiate(obj));
            obj.SetActive(false);
        }
        SpawnNextIndexOf();
    }
    void SpawnNextIndexOf()
    {
        if (spawnIndex < objectsToAttach.Count)
        {

        }
    }

}
