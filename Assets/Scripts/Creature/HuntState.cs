using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HuntState : IAIState
{
    private float investigationTimer;

    public void EnterState(AI_StateMachine ai)
    {
        Debug.Log("Entrando en estado de Caza.");
        ai.movement.SetMovementProfile(ai.config.huntSpeed, ai.config.acceleration);

        // Le decimos al sistema de animación que entre en modo cuadrúpedo para cazar.
        ai.animationBridge.SetLocomotionMode(LocomotionMode.Quadruped);

        // Le decimos al sistema de LookAt que mire a la amenaza actual
        if (ai.perception.CurrentHighestThreat is VisualStimulus visual)
        {
            ai.animationBridge.SetLookAtTarget(visual.Target);
        }

        investigationTimer = ai.config.investigationDuration;
    }

    public void UpdateState(AI_StateMachine ai)
    {
        // --- Condiciones de Transición ---

        // 1. Si el objetivo es visible y está en rango de ataque, atacar.
        if (ai.perception.CurrentHighestThreat is VisualStimulus &&
            Vector3.Distance(ai.transform.position, ai.playerTarget.position) <= ai.config.attackRange)
        {
            ai.TransitionToState(ai.attackState);
            return;
        }

        // 2. Si se pierde el rastro de todos los estímulos, volver a patrullar.
        if (ai.perception.CurrentHighestThreat == null)
        {
            ai.TransitionToState(ai.patrolState);
            return;
        }

        // --- Lógica del Estado ---

        // Moverse hacia la última posición conocida de la amenaza.
        ai.movement.MoveTo(ai.perception.CurrentHighestThreat.Position);

        // Si la IA llega al punto y no encuentra nada nuevo, espera un poco y se rinde.
        if (ai.navMeshAgent.remainingDistance < 0.5f)
        {
            investigationTimer -= Time.deltaTime;
            if (investigationTimer <= 0f)
            {
                // "Olvida" el estímulo para forzar una reevaluación y posible transición a Patrulla.
                ai.perception.ClearStimulus(ai.perception.CurrentHighestThreat);
            }
        }
    }

    public void ExitState(AI_StateMachine ai)
    {
        Debug.Log("Saliendo de estado de Caza.");
        ai.movement.Stop(); // Detenerse antes de cambiar de estado para evitar deslizamientos.
    }
}
