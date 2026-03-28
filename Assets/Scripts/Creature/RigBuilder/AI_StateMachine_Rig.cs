using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AI_StateMachine_Rig : MonoBehaviour
{
    // Referencias a todos los demás sistemas
    public AI_Configuration config;
    [HideInInspector] public AI_PerceptionSystem perception;
    [HideInInspector] public AI_MovementController movement;
    [HideInInspector] public NavMeshAgent navMeshAgent;
    [HideInInspector] public GenerativeLocomotion generativeLocomotion; // <-- NUEVA REFERENCIA
    [HideInInspector] public Transform playerTarget;

    private IAIState_Rig currentState;

    // Instancias de los estados para evitar 'new' constantes
    public readonly PatrolState_Rig patrolState = new PatrolState_Rig();
    public readonly HuntState_Rig huntState = new HuntState_Rig();
    public readonly AttackState_Rig attackState = new AttackState_Rig();

    // Puntos de ruta para la patrulla (ejemplo)
    public Transform[] patrolWaypoints;

    void Awake()
    {
        // Cache de componentes
        perception = GetComponent<AI_PerceptionSystem>();
        movement = GetComponent<AI_MovementController>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        generativeLocomotion = GetComponent<GenerativeLocomotion>(); // <-- OBTENER COMPONENTE
        playerTarget = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Start()
    {
        if (playerTarget == null)
        {
            Debug.LogError("No se encontró un objeto con el tag 'Player'. La IA podría no funcionar correctamente.");
            // Considera desactivar el componente si el jugador no existe
            this.enabled = false;
            return;
        }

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

    public void TransitionToState(IAIState_Rig nextState)
    {
        if (currentState != null)
        {
            currentState.ExitState(this);
        }
        currentState = nextState;
        currentState.EnterState(this);
    }
}