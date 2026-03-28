using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AI_StateMachine : MonoBehaviour
{
    // Referencias a todos los demás sistemas
    public AI_Configuration config;
    [HideInInspector] public AI_AnimationBridge animationBridge;
    [HideInInspector] public AI_PerceptionSystem perception;
    [HideInInspector] public AI_MovementController movement;
    [HideInInspector] public NavMeshAgent navMeshAgent; // El agente de navegación
    [HideInInspector] public Transform playerTarget;

    private IAIState currentState;

    // Instancias de los estados para evitar 'new' constantes
    public readonly PatrolState patrolState = new PatrolState();
    public readonly HuntState huntState = new HuntState();
    public readonly AttackState attackState = new AttackState();

    void Awake()
    {
        // Cache de componentes
        animationBridge = GetComponent<AI_AnimationBridge>();
        perception = GetComponent<AI_PerceptionSystem>();
        movement = GetComponent<AI_MovementController>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Start()
    {
        // El estado inicial es Patrullar
        TransitionToState(patrolState);
    }

    void Update()
    {
        // El estado actual es el único que necesita ejecutarse
        if (currentState != null)
        {
            currentState.UpdateState(this);
        }
    }

    public void TransitionToState(IAIState nextState)
    {
        if (currentState != null)
        {
            currentState.ExitState(this);
        }
        currentState = nextState;
        currentState.EnterState(this);
    }
}