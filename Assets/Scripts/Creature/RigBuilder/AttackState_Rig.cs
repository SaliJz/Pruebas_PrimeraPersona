using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState_Rig : IAIState_Rig
{
    private float attackTimer;

    public void EnterState(AI_StateMachine_Rig ai_rig)
    {
        Debug.Log("Entrando en estado de Ataque.");

        // Detenemos el movimiento físico y el de la animación procedural.
        ai_rig.movement.Stop();
        ai_rig.generativeLocomotion.StopMovement();

        attackTimer = ai_rig.config.attackCooldown;
    }

    public void UpdateState(AI_StateMachine_Rig ai_rig)
    {
        // Orientación suave del cuerpo hacia el jugador
        if (ai_rig.playerTarget != null)
        {
            Vector3 direction = (ai_rig.playerTarget.position - ai_rig.transform.position).normalized;
            direction.y = 0;
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                ai_rig.transform.rotation = Quaternion.Slerp(ai_rig.transform.rotation, lookRotation, Time.deltaTime * 5f);
            }
        }

        // --- Condición de Transición ---
        if (Vector3.Distance(ai_rig.transform.position, ai_rig.playerTarget.position) > ai_rig.config.attackRange)
        {
            ai_rig.TransitionToState(ai_rig.huntState);
            return;
        }

        // --- Lógica de Ataque ---
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            PerformAttack(ai_rig);
            attackTimer = ai_rig.config.attackCooldown;
        }
    }

    private void PerformAttack(AI_StateMachine_Rig ai_rig)
    {
        Debug.Log("IA realiza un ataque!");
        // Aquí se activaría la animación de ataque procedural de los brazos.
        // Ejemplo: ai.generativeLocomotion.TriggerArmAttack();

        var playerHealth = ai_rig.playerTarget.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(ai_rig.config.attackDamage);
        }
    }

    public void ExitState(AI_StateMachine_Rig ai)
    {
        Debug.Log("Saliendo de estado de Ataque.");
    }
}