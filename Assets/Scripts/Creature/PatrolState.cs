using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PatrolState : IAIState
{
    public void EnterState(AI_StateMachine ai)
    {
        Debug.Log("Entrando en estado de Patrulla.");
        // Aplicar configuración de movimiento de patrulla
        ai.movement.SetMovementProfile(ai.config.patrolSpeed, ai.config.acceleration);
    }

    public void UpdateState(AI_StateMachine ai)
    {
        // 1. CONDICIÓN DE TRANSICIÓN: Si hay una amenaza suficientemente alta, cazar.
        if (ai.perception.CurrentHighestThreat != null && ai.perception.CurrentHighestThreat.Intensity >= ai.config.huntThreshold)
        {
            ai.TransitionToState(ai.huntState);
            return;
        }

        // 2. LÓGICA DEL ESTADO: Moverse a puntos aleatorios.
        if (!ai.navMeshAgent.hasPath || ai.navMeshAgent.remainingDistance < 1.0f)
        {
            Vector3 randomPoint = ai.transform.position + Random.insideUnitSphere * 20f;
            NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 20f, NavMesh.AllAreas);
            ai.movement.MoveTo(hit.position);
        }
    }

    public void ExitState(AI_StateMachine ai)
    {
        Debug.Log("Saliendo de estado de Patrulla.");
    }
}
