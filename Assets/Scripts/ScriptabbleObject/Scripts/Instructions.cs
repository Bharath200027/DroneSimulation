using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor;


//Summary :
//      Create Scripttable Object of this Script in RESOURCES folder
//      This Class is used to manage the instruction between different scene
//      To Create Scriptabble Object, Do Right Click and create the object and Keep the Name Of That Object as "_Instructions"
[CreateAssetMenu(fileName = "New _Instructions", menuName = "ScriptableObjects/_Instructions", order = 1)]
public class Instructions : ScriptableObject
{
    public List<InstructionPhrase> phrases = new List<InstructionPhrase>();
    private static Instructions _instance;
    private const string _loadPath = "_Instructions";
    public static Instructions Instance
    {
        get
        {

            if (_instance == null)
            {
                Debug.Log("trying to Find _INSTRUCTIONS");
                _instance = Resources.Load(_loadPath) as Instructions;
            }

            if (_instance != null)
            {
                Debug.Log("Null ? _INSTRUCTIONS" + _instance);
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
    public Instruction this[int key]
    {
        get
        {
            if(key < phrases.Count)
            {
                Debug.Log("KEY VALUE _INSTRUCTIONS: " + key);
                return phrases[key].value;
            }
            return null;
        }
    }
}

[Serializable]
public class InstructionPhrase
{
    public Instruction value;
}
[Serializable]
public class Instruction
{
    public string title;
    public string description;
    //public Phases phase;
}

