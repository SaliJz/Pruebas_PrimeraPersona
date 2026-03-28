using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAIState_Rig
{
    void EnterState(AI_StateMachine_Rig ai_rig);
    void UpdateState(AI_StateMachine_Rig ai_rig);
    void ExitState(AI_StateMachine_Rig ai_rig);
}