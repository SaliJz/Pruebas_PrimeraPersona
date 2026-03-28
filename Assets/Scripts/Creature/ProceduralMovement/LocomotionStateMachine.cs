using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LocomotionStateMachine
{
    [Header("Configuración de Estados")]
    public float transitionThreshold = 0.5f;
    public float transitionDuration = 1f;

    private ProceduralCreatureController controller;
    private float transitionTimer = 0f;
    private LocomotionMode previousMode;
    private LocomotionMode targetMode;

    public void Initialize(ProceduralCreatureController ctrl)
    {
        controller = ctrl;
        previousMode = controller.currentMode;
        targetMode = controller.currentMode;
    }

    public void UpdateState()
    {
        // Lógica para determinar cuándo cambiar de modo
        CheckForModeChange();

        // Manejar transiciones
        HandleTransitions();

        // Actualizar parámetros del Animator
        UpdateAnimatorParameters();
    }

    private void CheckForModeChange()
    {
        // Ejemplo de lógica: cambiar a cuadrúpedo si el jugador está cerca y abajo
        if (controller.lookAtController.target != null)
        {
            Vector3 toTarget = controller.lookAtController.target.position - controller.transform.position;
            float distance = toTarget.magnitude;
            float heightDifference = toTarget.y;

            // Lógica de ejemplo para cambio de modo
            if (distance < 3f && heightDifference < -1f && controller.currentMode == LocomotionMode.Biped)
            {
                StartTransition(LocomotionMode.Quadruped);
            }
            else if (distance > 5f && controller.currentMode == LocomotionMode.Quadruped)
            {
                StartTransition(LocomotionMode.Biped);
            }
        }
    }

    private void StartTransition(LocomotionMode newMode)
    {
        if (controller.currentMode != LocomotionMode.Transition)
        {
            previousMode = controller.currentMode;
            targetMode = newMode;
            controller.currentMode = LocomotionMode.Transition;
            transitionTimer = 0f;
        }
    }

    private void HandleTransitions()
    {
        if (controller.currentMode == LocomotionMode.Transition)
        {
            transitionTimer += Time.deltaTime;
            float progress = transitionTimer / transitionDuration;

            // Interpolar configuraciones durante la transición
            InterpolateTransition(progress);

            if (progress >= 1f)
            {
                // Completar transición
                controller.currentMode = targetMode;
                transitionTimer = 0f;
            }
        }
    }

    private void InterpolateTransition(float progress)
    {
        // Interpolar curvatura de columna
        float bendAmount = 0f;
        if (previousMode == LocomotionMode.Biped && targetMode == LocomotionMode.Quadruped)
        {
            bendAmount = progress;
        }
        else if (previousMode == LocomotionMode.Quadruped && targetMode == LocomotionMode.Biped)
        {
            bendAmount = 1f - progress;
        }

        controller.spineController.SetBendAmount(bendAmount);
    }

    private void UpdateAnimatorParameters()
    {
        // Actualizar parámetros del Animator según el estado actual
        controller.animator.SetInteger("LocomotionMode", (int)controller.currentMode);
        controller.animator.SetBool("IsTransitioning", controller.currentMode == LocomotionMode.Transition);

        if (controller.currentMode == LocomotionMode.Transition)
        {
            float progress = transitionTimer / transitionDuration;
            controller.animator.SetFloat("TransitionProgress", progress);
        }
    }
}