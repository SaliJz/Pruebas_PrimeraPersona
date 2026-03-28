using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState : IAIState
{
    private float attackTimer;

    public void EnterState(AI_StateMachine ai)
    {
        Debug.Log("Entrando en estado de Ataque.");
        ai.movement.Stop();
        attackTimer = ai.config.attackCooldown;

        // Aseguramos que el sistema de LookAt esté fijado en el jugador
        if (ai.playerTarget != null)
        {
            // Esta línea asume que has implementado el "puente" de animación.
            ai.animationBridge.SetLookAtTarget(ai.playerTarget);
        }
    }

    public void UpdateState(AI_StateMachine ai)
    {
        // --- 1. Control de Orientación Suave (MODIFICADO) ---
        // En lugar del 'transform.LookAt()' instantáneo, usamos una rotación suave
        // para el cuerpo. Esto evita conflictos con el LookAt procedural de la cabeza.
        if (ai.playerTarget != null)
        {
            // Calculamos la dirección hacia el jugador ignorando la diferencia de altura.
            Vector3 directionToPlayer = ai.playerTarget.position - ai.transform.position;
            directionToPlayer.y = 0; // Previene que el avatar se incline.

            // Si tenemos una dirección válida, creamos y aplicamos la rotación.
            if (directionToPlayer.sqrMagnitude > 0)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);

                // Usamos Quaternion.Slerp para una rotación fluida del cuerpo.
                // El '5f' es una velocidad de giro que puede ser extraída de AI_Configuration.
                ai.transform.rotation = Quaternion.Slerp(ai.transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
        }

        // --- 2. Condición de Transición (SIN CAMBIOS) ---
        // Si el jugador escapa del rango de ataque, volvemos a cazarlo.
        if (Vector3.Distance(ai.transform.position, ai.playerTarget.position) > ai.config.attackRange)
        {
            ai.TransitionToState(ai.huntState);
            return; // Salimos para no ejecutar la lógica de ataque en este frame.
        }

        // --- 3. Lógica del Estado (SIN CAMBIOS) ---
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            PerformAttack(ai);
            attackTimer = ai.config.attackCooldown; // Reiniciamos el temporizador.
        }
    }

    private void PerformAttack(AI_StateMachine ai)
    {
        Debug.Log("IA realiza un ataque!");

        // Buscar el componente de salud del jugador y aplicar daño.
        var playerHealth = ai.playerTarget.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(ai.config.attackDamage);
        }
    }

    public void ExitState(AI_StateMachine ai)
    {
        Debug.Log("Saliendo de estado de Ataque.");

        ai.animationBridge.SetLookAtTarget(null);
    }
}