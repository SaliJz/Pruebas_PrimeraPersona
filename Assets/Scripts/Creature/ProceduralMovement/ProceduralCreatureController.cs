using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;


[RequireComponent(typeof(Animator), typeof(RigBuilder))]
public class ProceduralCreatureController : MonoBehaviour
{
    [Header("Configuración de Estados")]
    public LocomotionMode currentMode = LocomotionMode.Biped;
    public float transitionSpeed = 2f;

    [Header("Referencias de Componentes")]
    public Animator animator;
    public RigBuilder rigBuilder;
    public Transform player; // Referencia al jugador para determinar la distancia

    [Header("Sistemas")]
    public FootPlacementSystem footPlacement;
    public SpineController spineController;
    public LookAtController lookAtController;
    public LocomotionStateMachine stateMachine;

    private int frameOffset = 0;

    private void Start()
    {
        InitializeSystems();

        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void InitializeSystems()
    {
        // Inicializar todos los sistemas
        footPlacement.Initialize(this);
        spineController.Initialize(this);
        lookAtController.Initialize(this);
        stateMachine.Initialize(this);
    }

    private void Update()
    {
        // Actualizar máquina de estados
        stateMachine.UpdateState();

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer > 50f)
        {
            // Desactivar IK y sistemas procedurales
            enabled = false;
        }

        if ((Time.frameCount + frameOffset) % 2 == 0)
        {
            footPlacement.UpdateFootPlacement();
        }
    }

    private void LateUpdate()
    {
        // Aplicar modificaciones procedurales DESPUÉS de la animación base
        footPlacement.UpdateFootPlacement();
        spineController.UpdateSpineBending();
        lookAtController.UpdateLookAt();
    }
}