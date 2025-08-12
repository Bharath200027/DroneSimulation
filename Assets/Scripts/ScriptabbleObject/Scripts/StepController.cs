using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//Summary :
//      Create Scripttable Object of this Script in RESOURCES folder
//      This Class is used to Control Step Number and Manage Global Conditions and their Status
//      To Create Scriptabble Object, Do Right Click and Keep the Name Of That Object as "Steps_Conditions"
[CreateAssetMenu(fileName = "New Steps_Conditions", menuName = "ScriptableObjects/StepController", order = 1)]
public class StepController : ScriptableObject
{
    [Tooltip("Want to Reset All the Condition to False on Start?")]
    public bool isReset;
    public bool populateConditions;
    public Condition[] conditions;
    public int currentStep = 0;
    private static StepController _instance;
    private const string _loadPath = "Steps_Conditions";
    

    private Dictionary<ConditionDescription, int> conditionMap = new Dictionary<ConditionDescription, int>();
    

    public static StepController Instance
    {
        get
        {
            if(_instance == null)
            {
                Debug.Log("trying to Find");
                _instance = Resources.Load(_loadPath) as StepController;
                if(Application.isEditor &&  _instance.populateConditions)
                    _instance.Populate();
                _instance.AddConditionsToMap();
                if(_instance.isReset)
                    _instance.Reset();

            }
            
            if(_instance != null)
            {
                return _instance;
            }
                

            Debug.Log("Null");
            return null;
        }
        set
        {
            _instance = value;
        }
    }

    private void Populate()
    {
        List<Condition> list = new List<Condition>();

        foreach (ConditionDescription cType in Enum.GetValues(typeof(ConditionDescription)))
        {

            Debug.Log("Value of " + cType);
            Condition dummy = new Condition();
            dummy.description = cType;
            list.Add(dummy);
        }
        conditions = list.ToArray();
    }

    public void Reset()
    {
        // If there are no conditions, do nothing.
        if (conditions == null)
            return;

        // Set all of the conditions to not satisfied.
        for (int i = 0; i < conditions.Length; i++)
        {
            conditions[i].isSatisfied = false;
        }
        currentStep = 0;
    }

    public static bool CheckCondition(Condition requireCondition)
    {
        if (Instance.conditionMap.Count != Instance.conditions.Length)
        {
            Instance.AddConditionsToMap();
        }

        Condition[] allConditions = Instance.conditions;

        // If there is at least one condition...
        if (allConditions != null && allConditions[0] != null)
        {
            int idx;

            if(Instance.conditionMap.ContainsKey(requireCondition.description))
            {
                Instance.conditionMap.TryGetValue(requireCondition.description, out idx);
                return allConditions[idx].isSatisfied == requireCondition.isSatisfied;
            }
        }
        return false;
      
    }

    public static void SetConditionValue(ConditionDescription requireConditionDescription, bool isSatisfied)
    {
        if (Instance.conditionMap.Count != Instance.conditions.Length)
        {
            Instance.AddConditionsToMap();
        }

        Condition[] allConditions = Instance.conditions;

        // If there is at least one condition...
        if (allConditions != null && allConditions[0] != null)
        {
            int idx;

            if (Instance.conditionMap.ContainsKey(requireConditionDescription))
            {
                Instance.conditionMap.TryGetValue(requireConditionDescription, out idx);
                allConditions[idx].isSatisfied = isSatisfied;
            }
        }
        

    }

    public static void SetCondition(Condition toBeSetCondition, bool updateStep, int key = -1)
    {
        //Debug.Log("DEBUG : SET CONDITION FUNCTION CALLED");

        if (Instance.conditionMap.Count != Instance.conditions.Length)
        {
            Instance.AddConditionsToMap();
        }
        //Debug.Log("DEBUG : SET CONDITION FUNCTION CALLED - 2");
        if (Instance.conditions != null && Instance.conditions[0] != null)
        {
            // Debug.Log("DEBUG : SET CONDITION FUNCTION CALLED - 3");
            //Debug.Log("Instance :? " + Instance.conditionMap.Count + " ::: ????? " +Instance.conditions.Length);
            //Instance.DebugNames();
            int idx;
            if (Instance.conditionMap.ContainsKey(toBeSetCondition.description))
            {
                //Debug.Log("DEBUG : SET CONDITION FUNCTION CALLED - 4");
                Instance.conditionMap.TryGetValue(toBeSetCondition.description, out idx);

                //If New Value of Condition and Old Value is same then return
                if (Instance.conditions[idx].isSatisfied == toBeSetCondition.isSatisfied)
                    return;

                Instance.conditions[idx].isSatisfied = toBeSetCondition.isSatisfied;

                if (updateStep)
                {
                    if (key < 0)
                        Instance.currentStep++;
                    else
                        Instance.currentStep = key;
                }
                Debug.Log("DEBUG : NEXT STEP : " + Instance.currentStep);
            }
            else
            {
                Debug.LogError("Can not set condition. It is not present in Global Object");
            }
        }
    }

    //To Find Condition Status Quickly
    private void AddConditionsToMap()
    {
        //Debug.Log("Add Condition to Map");
        if(conditionMap.Count != conditions.Length)
        {
            conditionMap.Clear();
           // Debug.Log("Add Condition to Map :: ?? Clear");
        }
       // Debug.Log("Add Condition to Map :: ?? Length :: " +conditions.Length);
        for (int i = 0 ; i < conditions.Length ; i++)
        {
            conditionMap.Add(conditions[i].description, i);
        }
    }

    private void DebugNames()
    {
        foreach(ConditionDescription c in conditionMap.Keys)
        {
            Debug.Log("Enum Name : "+c);
        }
    }
}


