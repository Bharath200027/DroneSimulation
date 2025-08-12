using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstructionAction : ActionPerformer
{

    public override void PerfromAction()
    {
        Debug.Log("DEBUG : LOAD INSTRUCTION CALLING");
        InstructionTextManager.Instance.LoadInstruction();
    }
}
