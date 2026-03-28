using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleProceduralTester : MonoBehaviour
{
    [Header("Referencias")]
    public ProceduralCreatureController_Avatar controller;
    public Transform playerTarget;

    [Header("Testing Controls")]
    public KeyCode toggleModeKey = KeyCode.Space;
    public KeyCode resetKey = KeyCode.R;

    [Header("Debug Info")]
    public bool showDebugInfo = true;

    void Start()
    {
        // Auto-encontrar controlador si no está asignado
        if (controller == null)
        {
            controller = Object.FindFirstObjectByType<ProceduralCreatureController_Avatar>();
        }

        // Auto-asignar jugador como target
        if (playerTarget == null && Camera.main != null)
        {
            playerTarget = Camera.main.transform;
        }

        if (controller != null && playerTarget != null)
        {
            controller.lookAtController.SetTarget(playerTarget);
        }
    }

    void Update()
    {
        HandleInput();

        if (showDebugInfo)
        {
            //DisplayDebugInfo();
        }
    }

    private void HandleInput()
    {
        if (controller == null) return;

        // Toggle entre bípedo y cuadrúpedo
        if (Input.GetKeyDown(toggleModeKey))
        {
            LocomotionMode newMode = (controller.currentMode == LocomotionMode.Biped) ?
                LocomotionMode.Quadruped : LocomotionMode.Biped;

            controller.stateMachine.ForceTransition(newMode);
            Debug.Log($"Cambiando a modo: {newMode}");
        }

        // Reset posición
        if (Input.GetKeyDown(resetKey))
        {
            controller.stateMachine.ForceTransition(LocomotionMode.Biped);
            Debug.Log("Reset a modo bípedo");
        }
    }

    private void OnGUI()
    {
        if (controller == null) return;

        // Información en pantalla
        string info = $"Modo Actual: {controller.currentMode}\n" +
                     $"Target Distancia: {(playerTarget ? Vector3.Distance(transform.position, playerTarget.position).ToString("F1") : "No target")}\n" +
                     $"Bones Encontrados:\n" +
                     $"  LeftFoot: {(controller.leftFoot ? "Si" : "No")}\n" +
                     $"  RightFoot: {(controller.rightFoot ? "Si" : "No")}\n" +
                     $"  Head: {(controller.head ? "Si" : "No")}\n" +
                     $"  Spine: {(controller.spine ? "Si" : "No")}\n\n" +
                     $"Controles:\n" +
                     $"  {toggleModeKey} - Toggle Modo\n" +
                     $"  {resetKey} - Reset";

        // Mostrar en la esquina superior izquierda
        GUI.Label(new Rect(20, 20, 600, 400), info); 
    }

    void OnDrawGizmos()
    {
        if (controller == null || !showDebugInfo) return;

        // Dibujar esfera de detección
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, controller.stateMachine.detectionRange);

        // Dibujar línea hacia el target
        if (playerTarget != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, playerTarget.position);
        }

        // Dibujar posiciones de pies
        if (controller.leftFoot != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(controller.leftFoot.position, 0.1f);
        }

        if (controller.rightFoot != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(controller.rightFoot.position, 0.1f);
        }
    }
}