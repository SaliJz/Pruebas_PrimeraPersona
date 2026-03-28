using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HuntState_Rig : IAIState_Rig
{
    private float investigationTimer;

    public void EnterState(AI_StateMachine_Rig ai_rig)
    {
        Debug.Log("Entrando en estado de Caza.");

        // Configura la animación procedural para correr
        float huntFrequency = 2.8f;
        float huntStepLength = 1.3f;
        ai_rig.generativeLocomotion.SetLocomotionParameters(huntFrequency, huntStepLength, GenerativeLocomotion.LocomotionMode.Quadruped);

        // Sincroniza la velocidad del NavMeshAgent con la animación
        ai_rig.navMeshAgent.speed = huntFrequency * huntStepLength;
        ai_rig.navMeshAgent.isStopped = false;

        investigationTimer = ai_rig.config.investigationDuration;
    }

    public void UpdateState(AI_StateMachine_Rig ai_rig)
    {
        // --- Condiciones de Transición ---
        // 1. Si el objetivo es visible y está en rango de ataque, atacar.
        if (ai_rig.perception.CurrentHighestThreat is VisualStimulus &&
            Vector3.Distance(ai_rig.transform.position, ai_rig.playerTarget.position) <= ai_rig.config.attackRange)
        {
            ai_rig.TransitionToState(ai_rig.attackState);
            return;
        }

        // 2. Si se pierde el rastro de todos los estímulos, volver a patrullar.
        if (ai_rig.perception.CurrentHighestThreat == null)
        {
            ai_rig.TransitionToState(ai_rig.patrolState);
            return;
        }

        // --- Lógica del Estado ---
        // Moverse hacia la última posición conocida de la amenaza.
        ai_rig.movement.MoveTo(ai_rig.perception.CurrentHighestThreat.Position);

        // Si la IA llega al punto y no encuentra nada nuevo, espera un poco y se rinde.
        if (!ai_rig.navMeshAgent.pathPending && ai_rig.navMeshAgent.remainingDistance < 0.5f)
        {
            investigationTimer -= Time.deltaTime;
            if (investigationTimer <= 0f)
            {
                ai_rig.perception.ClearStimulus(ai_rig.perception.CurrentHighestThreat);
            }
        }
        else
        {
            // Reiniciar el temporizador si todavía está en camino
            investigationTimer = ai_rig.config.investigationDuration;
        }
    }

    public void ExitState(AI_StateMachine_Rig ai_rig)
    {
        Debug.Log("Saliendo de estado de Caza.");
    }
}