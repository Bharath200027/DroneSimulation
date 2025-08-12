using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsectSittingController : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> insectsList = new List<GameObject>();
    List<int> indexNumbers = new List<int>();
    private void Start()
    {
        WithForeachLoop();
    }

    void WithForeachLoop()
    {
        foreach (Transform child in transform)
        {
            // print("Foreach Loop: " + child);
            insectsList.Add(child.gameObject);
        }
    }

    bool CheckAllActive()
    {
        bool allActive = false;
        foreach (var item in insectsList)
        {
            if (item.activeInHierarchy)
            {
                allActive = true;
            }
            else
            {
                allActive = false;
                Debug.Log("Not active");
                return allActive;
                // break;
            }
        }
        return allActive;
    }
    public void AppearInsects()
    {
        StartCoroutine(DelaySpawn());
    }
    int RandomNumberGen()
    {
        System.Random random = new System.Random();
        int index = random.Next(insectsList.Count);
        while (FindNumber(index))
        {
            index = random.Next(insectsList.Count);
        }
        // Debug.Log("Index Number " + index);
        indexNumbers.Add(index);
        return index;
    }
    private bool FindNumber(int number)
    {
        for (int i = 0; i < indexNumbers.Count; i++)
        {
            if (indexNumbers[i].Equals(number))
            {
                return true;
            }
        }
        return false;
    }
    IEnumerator DelaySpawn()
    {
        for (int i = 0; i < insectsList.Count; i++)
        {
            int number = RandomNumberGen();
            GameObject insect = insectsList[number];
            insect.SetActive(true);
            yield return new WaitForSeconds(0.05f);
        }
    }
}
