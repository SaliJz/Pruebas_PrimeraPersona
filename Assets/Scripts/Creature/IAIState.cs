using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAIState
{
    void EnterState(AI_StateMachine ai);
    void UpdateState(AI_StateMachine ai);
    void ExitState(AI_StateMachine ai);
}