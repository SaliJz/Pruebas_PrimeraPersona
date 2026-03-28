using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolState_Rig : IAIState_Rig
{
    private int currentWaypointIndex = 0;

    public void EnterState(AI_StateMachine_Rig ai_rig)
    {
        Debug.Log("Entrando en estado de Patrulla.");

        // Configura la animación procedural para un caminar lento
        float walkFrequency = 1.5f;
        float walkStepLength = 0.8f;
        ai_rig.generativeLocomotion.SetLocomotionParameters(walkFrequency, walkStepLength, GenerativeLocomotion.LocomotionMode.Biped);

        // Sincroniza la velocidad del NavMeshAgent con la animación
        ai_rig.navMeshAgent.speed = walkFrequency * walkStepLength;
        ai_rig.navMeshAgent.isStopped = false;

        // Iniciar el movimiento hacia el primer punto de ruta
        if (ai_rig.patrolWaypoints.Length > 0)
        {
            ai_rig.movement.MoveTo(ai_rig.patrolWaypoints[currentWaypointIndex].position);
        }
    }

    public void UpdateState(AI_StateMachine_Rig ai_rig)
    {
        // --- Condición de Transición ---
        // Si se detecta una amenaza suficientemente fuerte, pasar a cazar.
        if (ai_rig.perception.CurrentHighestThreat != null && ai_rig.perception.CurrentHighestThreat.Intensity >= ai_rig.config.huntThreshold)
        {
            ai_rig.TransitionToState(ai_rig.huntState);
            return;
        }

        // --- Lógica del Estado ---
        // Si no hay puntos de ruta, no hacer nada.
        if (ai_rig.patrolWaypoints.Length == 0) return;

        // Si la IA ha llegado cerca de su destino, elige el siguiente punto de ruta.
        if (!ai_rig.navMeshAgent.pathPending && ai_rig.navMeshAgent.remainingDistance < 0.5f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % ai_rig.patrolWaypoints.Length;
            ai_rig.movement.MoveTo(ai_rig.patrolWaypoints[currentWaypointIndex].position);
        }
    }

    public void ExitState(AI_StateMachine_Rig ai_rig)
    {
        Debug.Log("Saliendo de estado de Patrulla.");
        // No es estrictamente necesario detener el movimiento aquí, ya que el siguiente estado lo gestionará.
    }
}