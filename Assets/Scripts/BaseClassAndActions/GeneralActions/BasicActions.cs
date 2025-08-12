
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;


// Summary:
//     This Class is Used to Perform All Basic Functions like Enable/Disable GameObjects, Colliders, Highlighters, and setting postions, rotations, conditions.
//     Here we are doing all basic functions using one script only.
//     Keep the variable value to null if you don't want to perform operation related to that variable.


public class BasicActions : ActionPerformer
{

    // _gameObjects:
    //     contains active status of gameobject and gameobjectRef itself.

    [SerializeField]
    private FieldsForGameObjectActions[] _gameObjects;
    private GameObjectAction gameObjectAction;

    // _highlightObjs:
    //     contains active status of highlighter and highlighterObjectRef itself.
    [Header("Change Material Action :: Keep isHighlight True Only!")]
    [SerializeField]
    private FieldsForHighlightAction[] _highlightObjs;
    private HighlighterAction highlighterAction;

    // _colliders:
    //     contains active status of collider and colliderObjectRef itself.
    [SerializeField]
    private FieldsForColliderAction[] _colliders;
    private ColliderAction colliderAction;

    // _unityActions:
    //     contains different Unity Actions which developer want to perform.
    [SerializeField]
    private FieldsForUnityEventAction _unityActions;
    private UnityEventAction unityEventAction;

    // _multiConditions:
    //     contains different conditions and their true/false status to setting.
    [SerializeField]
    private FieldsForMultiConditionAction _multiCondition;
    private MultiCondtionSetAction multiConditionAction;

    // _positions:
    //     contains different positions and objRef to set its positions.
    [SerializeField]
    private FieldsForPositionAction[] _positions;
    private PositionAction positionAction;

    // _rotations:
    //     contains different rotations and objRef to set its rotaions.
    [SerializeField]
    private FieldsForRotationAction[] _rotations;
    private RotationAction rotationAction;

    // _transforms:
    //     contains different transforms and objRef to set its transform.
    [SerializeField]
    private FieldsForTransformAction[] _transforms;
    private TransformAction transformAction;


    // _instructionAction:
    //     contains instructionAction Reference.

    private InstructionAction _instructionAction;

    // _callActions:
    //    contains all the reference of different Actions.
    [SerializeField]
    private ActionPerformer[] _callActions;


    [Space]
    [Header("Conditions and Steps Related")]
    // _useRequireCondition:
    //    true -> Should Satisfy Require Condition to work.
    //    false -> No need to satisfy any Condition to work. 
    [SerializeField]
    private bool _useRequireCondition;

    // _requireConditions:
    //    contains all Require Condition Which should Be satisfied.
    [SerializeField]
    private Condition[] _requireConditions;


    //step count will be updated in backend
    // _wantToUpdateStep:
    //    true -> Steps Will be updated
    //     false => Step will not be updated
    [SerializeField]
    private bool _wantToUpdateStep;

    // _stepNumber:
    //    to skip the instruction and step
    [SerializeField]
    private int _stepNumber = -1;


    // _wantToUpdateInstruction:
    //    true -> Instruction Will be updated
    //     false => Instruction will not be updated
    [SerializeField]
    private bool _wantToUpdateInstruction;

    //_lastCallTime
    //      contains the value at which time steps was updated last.
    private float _lastCallTime = -2;


    private void Start()
    {
        gameObjectAction = _gameObjects.Length > 0 ? gameObject.AddComponent<GameObjectAction>() : null;
        highlighterAction = _highlightObjs.Length > 0 ? gameObject.AddComponent<HighlighterAction>() : null;
        colliderAction = _colliders.Length > 0 ? gameObject.AddComponent<ColliderAction>() : null;
        positionAction = _positions.Length > 0 ? gameObject.AddComponent<PositionAction>() : null;
        rotationAction = _rotations.Length > 0 ? gameObject.AddComponent<RotationAction>() : null;
        multiConditionAction = gameObject.AddComponent<MultiCondtionSetAction>();
        unityEventAction = gameObject.AddComponent<UnityEventAction>();
        transformAction = _transforms.Length > 0 ? gameObject.AddComponent<TransformAction>() : null;
        _instructionAction = FindObjectOfType<InstructionAction>();
    }
    public override void PerfromAction()
    {
        if (_useRequireCondition)
        {
            if (CheckRequireCondition(_requireConditions))
            {
                PerformAllActions();
            }
            else
            {
                return;
            }
        }
        else
        {
            PerformAllActions();
        }
    }

    private void PerformAllActions()
    {
        Debug.Log("Basic Perform Action :" + gameObject.name);
        if (_wantToUpdateStep && Time.time - _lastCallTime > 2f)
        {
            if (_stepNumber != -1)
            {
                StepController.Instance.currentStep = _stepNumber;
            }
            else
            {
                StepController.Instance.currentStep++;
            }
            _lastCallTime = Time.time;
        }
        else if (_wantToUpdateStep)
        {
            return;
        }

        //Debug.Log("Basic Perform Action 2");


        //****************Execution Order****************************************** 
        //UnityEvents
        //GameObjects
        //Highlighters
        //Colliders
        //MultiCondition
        //Position
        //Rotation
        //Transform
        //CallActions
        //****************End****************************************
        PerformUnityEventActions();
        PerformGameObjectAction();
        PerformHighlighterAction();
        PerformColliderAction();
        PerformMultiConditonAction();
        PerformPositionAction();
        PerformRotationAction();
        PerformTransformAction();
        PerformCallActions();

        if (_instructionAction && _wantToUpdateInstruction)
            _instructionAction.PerfromAction();
    }

    private void PerformCallActions()
    {
        foreach (ActionPerformer a in _callActions)
            a.PerfromAction();
    }
    //Self Explain Functions To Perform Actions
    private void PerformMultiConditonAction()
    {
        if (multiConditionAction == null || _multiCondition == null)
        {
            return;
        }
        multiConditionAction.SetValue(_multiCondition);
        multiConditionAction.PerfromAction();

    }
    private void PerformUnityEventActions()
    {
        if (_unityActions == null || unityEventAction == null)
        {
            return;
        }

        unityEventAction.SetValue(_unityActions);
        unityEventAction.PerfromAction();
    }
    private void PerformInstructionAction()
    {
        if (_wantToUpdateInstruction == true)
        {
            _instructionAction.PerfromAction();
        }
    }
    private void PerformGameObjectAction()
    {
        //Debug.Log("Basic Perform GameObjectAction");
        if (_gameObjects == null || gameObjectAction == null)
            return;

        //Debug.Log("Basic Perform GameObjectAction 2");

        gameObjectAction.SetValue(_gameObjects);
        gameObjectAction.PerfromAction();

        //Debug.Log("Basic Perform GameObjectAction 3");
    }
    private void PerformHighlighterAction()
    {
        if (_highlightObjs == null || highlighterAction == null)
            return;

        highlighterAction.SetValue(_highlightObjs);
        highlighterAction.PerfromAction();
    }
    private void PerformColliderAction()
    {
        if (_colliders == null || colliderAction == null)
            return;

        colliderAction.SetValue(_colliders);
        colliderAction.PerfromAction();

    }
    private void PerformPositionAction()
    {
        if (_positions == null || positionAction == null)
            return;

        positionAction.SetValue(_positions);
        positionAction.PerfromAction();
    }
    private void PerformRotationAction()
    {
        if (_rotations == null || rotationAction == null)
            return;


        rotationAction.SetValue(_rotations);
        rotationAction.PerfromAction();

    }

    private void PerformTransformAction()
    {
        //print("IN TRANSFORM ACTION");
        if (_transforms == null || transformAction == null)
            return;

        transformAction.SetValue(_transforms);
        transformAction.PerfromAction();

    }

    //End Of Perform Action Function


    // Summary:
    //     To Check all require Conditions are satisfied or not.
    // Parameter:
    //     requireConditions :
    //          Array of all require conditions
    // Return:
    //     bool : 
    //        contains value that is it satisfied or not.
    private bool CheckRequireCondition(Condition[] requireConditions)
    {
        bool ans = true;

        foreach (Condition c in requireConditions)
        {
            ans = ans && StepController.CheckCondition(c);

            if (!ans)
                break;
        }

        return ans;
    }

}