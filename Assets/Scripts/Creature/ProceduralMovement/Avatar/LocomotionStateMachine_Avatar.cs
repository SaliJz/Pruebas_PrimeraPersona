using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LocomotionStateMachine_Avatar
{
    [Header("Configuración")]
    public float transitionDuration = 1f;
    public float detectionRange = 5f;

    private ProceduralCreatureController_Avatar controller;
    private float transitionTimer = 0f;
    private LocomotionMode previousMode;
    private LocomotionMode targetMode;

    public void Initialize(ProceduralCreatureController_Avatar ctrl)
    {
        controller = ctrl;
        previousMode = controller.currentMode;
        targetMode = controller.currentMode;
    }

    public void UpdateState()
    {
        CheckForModeChange();
        HandleTransitions();
        UpdateAnimatorParameters();
    }

    private void CheckForModeChange()
    {
        // Lógica simple de ejemplo
        if (controller.lookAtController.target != null)
        {
            float distance = Vector3.Distance(
                controller.transform.position,
                controller.lookAtController.target.position
            );

            if (distance < detectionRange && controller.currentMode == LocomotionMode.Biped)
            {
                ForceTransition(LocomotionMode.Quadruped);
            }
            else if (distance > detectionRange * 1.5f && controller.currentMode == LocomotionMode.Quadruped)
            {
                ForceTransition(LocomotionMode.Biped);
            }
        }
    }

    public void ForceTransition(LocomotionMode newMode)
    {
        if (controller.currentMode != LocomotionMode.Transition && controller.currentMode != newMode)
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

            if (progress >= 1f)
            {
                controller.currentMode = targetMode;
                transitionTimer = 0f;
            }
        }
    }

    private void UpdateAnimatorParameters()
    {
        if (controller.animator != null)
        {
            controller.animator.SetInteger("LocomotionMode", (int)controller.currentMode);
            controller.animator.SetBool("IsTransitioning", controller.currentMode == LocomotionMode.Transition);

            if (controller.currentMode == LocomotionMode.Transition)
            {
                float progress = transitionTimer / transitionDuration;
                controller.animator.SetFloat("TransitionProgress", progress);
            }
        }
    }
}