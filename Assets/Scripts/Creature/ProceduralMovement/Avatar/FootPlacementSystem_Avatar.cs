using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FootPlacementSystem_Avatar
{
    [Header("Configuración de Raycast")]
    public LayerMask groundLayer = -1;
    public float rayDistance = 2f;
    public float footOffset = 0.1f;
    public float maxFootLift = 0.5f; // Máxima altura que puede levantar el pie

    [Header("Suavizado")]
    public float positionSmoothTime = 0.1f;
    public float rotationSmoothTime = 0.1f;

    [Header("Configuración de Paso")]
    public float stepHeight = 0.3f;
    public float stepSpeed = 5f;
    public float stepThreshold = 0.8f; // Distancia mínima para dar un paso

    // Variables privadas
    private ProceduralCreatureController_Avatar controller;
    private Vector3[] originalFootPositions = new Vector3[4];
    private Vector3[] targetFootPositions = new Vector3[4];
    private Vector3[] footVelocities = new Vector3[4];
    private bool[] isFootStepping = new bool[4];
    private float[] stepProgress = new float[4];

    public void Initialize(ProceduralCreatureController_Avatar ctrl)
    {
        controller = ctrl;

        // Guardar posiciones originales
        if (controller.leftFoot != null) originalFootPositions[0] = controller.leftFoot.position;
        if (controller.rightFoot != null) originalFootPositions[1] = controller.rightFoot.position;
        if (controller.leftHand != null) originalFootPositions[2] = controller.leftHand.position;
        if (controller.rightHand != null) originalFootPositions[3] = controller.rightHand.position;

        // Inicializar targets
        for (int i = 0; i < 4; i++)
        {
            targetFootPositions[i] = originalFootPositions[i];
        }
    }

    public void UpdateFootPlacement()
    {
        if (controller.leftFoot != null && controller.rightFoot != null)
        {
            UpdateFootPlacement(controller.leftFoot, 0, true);
            UpdateFootPlacement(controller.rightFoot, 1, true);
        }

        // Solo actualizar manos en modo cuadrúpedo
        if (controller.currentMode == LocomotionMode.Quadruped || controller.currentMode == LocomotionMode.Transition)
        {
            if (controller.leftHand != null && controller.rightHand != null)
            {
                UpdateFootPlacement(controller.leftHand, 2, false);
                UpdateFootPlacement(controller.rightHand, 3, false);
            }
        }
    }

    private void UpdateFootPlacement(Transform limb, int index, bool isFoot)
    {
        // Raycast para encontrar el suelo
        Vector3 rayOrigin = limb.position + Vector3.up * 0.5f;
        RaycastHit hit;

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, rayDistance, groundLayer))
        {
            Vector3 groundPoint = hit.point + hit.normal * footOffset;

            // Verificar si necesitamos dar un paso
            float distanceToTarget = Vector3.Distance(limb.position, groundPoint);

            if (distanceToTarget > stepThreshold && !isFootStepping[index])
            {
                // Iniciar paso
                StartStep(index, groundPoint);
            }

            // Actualizar paso si está en progreso
            if (isFootStepping[index])
            {
                UpdateStep(limb, index, groundPoint);
            }
            else
            {
                // Aplicar ajuste suave sin dar paso
                ApplyGentleAdjustment(limb, index, groundPoint);
            }
        }

        // Debug
        Debug.DrawRay(rayOrigin, Vector3.down * rayDistance, Color.red);
        if (hit.collider != null)
        {
            Debug.DrawRay(hit.point, hit.normal * 0.5f, Color.green);
        }
    }

    private void StartStep(int index, Vector3 targetPosition)
    {
        isFootStepping[index] = true;
        stepProgress[index] = 0f;
        targetFootPositions[index] = targetPosition;
    }

    private void UpdateStep(Transform limb, int index, Vector3 targetPosition)
    {
        stepProgress[index] += Time.deltaTime * stepSpeed;

        if (stepProgress[index] >= 1f)
        {
            // Finalizar paso
            isFootStepping[index] = false;
            stepProgress[index] = 0f;
            limb.position = targetPosition;
        }
        else
        {
            // Interpolar con arco
            Vector3 startPos = limb.position;
            Vector3 midPos = Vector3.Lerp(startPos, targetPosition, 0.5f) + Vector3.up * stepHeight;

            Vector3 newPos;
            if (stepProgress[index] < 0.5f)
            {
                // Primera mitad del paso (subida)
                float t = stepProgress[index] * 2f;
                newPos = Vector3.Lerp(startPos, midPos, t);
            }
            else
            {
                // Segunda mitad del paso (bajada)
                float t = (stepProgress[index] - 0.5f) * 2f;
                newPos = Vector3.Lerp(midPos, targetPosition, t);
            }

            limb.position = newPos;
        }
    }

    private void ApplyGentleAdjustment(Transform limb, int index, Vector3 targetPosition)
    {
        // Solo aplicar ajustes menores sin levantar el pie
        float adjustmentAmount = Mathf.Min(Vector3.Distance(limb.position, targetPosition), maxFootLift);
        Vector3 adjustedTarget = Vector3.MoveTowards(limb.position, targetPosition, adjustmentAmount);

        limb.position = Vector3.SmoothDamp(
            limb.position,
            adjustedTarget,
            ref footVelocities[index],
            positionSmoothTime
        );
    }
}
