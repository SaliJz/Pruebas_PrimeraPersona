using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AI_StateMachine), typeof(ProceduralCreatureController_Avatar))]
public class AI_AnimationBridge : MonoBehaviour
{
    private AI_StateMachine ai;
    private ProceduralCreatureController_Avatar creatureController;
    private Animator animator;

    void Awake()
    {
        ai = GetComponent<AI_StateMachine>();
        creatureController = GetComponent<ProceduralCreatureController_Avatar>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Sincronizar velocidad
        // Obtiene la velocidad actual del NavMeshAgent y la pasa al Animator.
        float speed = ai.navMeshAgent.velocity.magnitude;
        animator.SetFloat("Speed", speed);
    }

    // 3. Métodos para que la IA los llame
    public void SetLocomotionMode(LocomotionMode mode)
    {
        creatureController.stateMachine.ForceTransition(mode);
    }

    public void SetLookAtTarget(Transform target)
    {
        creatureController.lookAtController.SetTarget(target);
    }
}
