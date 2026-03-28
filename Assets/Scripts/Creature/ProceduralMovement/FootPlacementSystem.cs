using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FootPlacementSystem
{
    [Header("Configuración de Pies")]
    public Transform leftFoot;
    public Transform rightFoot;
    public Transform leftFootIKTarget;
    public Transform rightFootIKTarget;

    [Header("Configuración de Manos (Modo Cuadrúpedo)")]
    public Transform leftHand;
    public Transform rightHand;
    public Transform leftHandIKTarget;
    public Transform rightHandIKTarget;

    [Header("Configuración de Raycast")]
    public LayerMask groundLayer = -1;
    public float rayDistance = 2f;
    public float footOffset = 0.1f;

    [Header("Suavizado")]
    public float positionSmoothTime = 0.1f;
    public float rotationSmoothTime = 0.1f;

    // Variables privadas para suavizado
    private Vector3[] footVelocities = new Vector3[4]; // 2 pies + 2 manos
    private Vector3[] targetPositions = new Vector3[4];
    private Quaternion[] targetRotations = new Quaternion[4];

    private ProceduralCreatureController controller;

    public void Initialize(ProceduralCreatureController ctrl)
    {
        controller = ctrl;

        // Inicializar posiciones objetivo
        targetPositions[0] = leftFoot.position;
        targetPositions[1] = rightFoot.position;
        targetPositions[2] = leftHand.position;
        targetPositions[3] = rightHand.position;

        // Inicializar rotaciones objetivo
        for (int i = 0; i < 4; i++)
        {
            targetRotations[i] = Quaternion.identity;
        }
    }

    public void UpdateFootPlacement()
    {
        // Actualizar pies
        UpdateLimbPlacement(leftFoot, leftFootIKTarget, 0, true);
        UpdateLimbPlacement(rightFoot, rightFootIKTarget, 1, true);

        // Actualizar manos solo en modo cuadrúpedo
        if (controller.currentMode == LocomotionMode.Quadruped || controller.currentMode == LocomotionMode.Transition)
        {
            UpdateLimbPlacement(leftHand, leftHandIKTarget, 2, false);
            UpdateLimbPlacement(rightHand, rightHandIKTarget, 3, false);
        }
    }

    private void UpdateLimbPlacement(Transform limb, Transform ikTarget, int index, bool isFoot)
    {
        // Raycast desde la posición del miembro hacia abajo
        Vector3 rayOrigin = limb.position + Vector3.up * 0.5f;
        RaycastHit hit;

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, rayDistance, groundLayer))
        {
            // Calcular posición objetivo con offset
            Vector3 targetPos = hit.point + hit.normal * footOffset;
            targetPositions[index] = targetPos;

            // Calcular rotación basada en la normal del suelo
            Vector3 forward = isFoot ? controller.transform.forward : -controller.transform.forward;
            targetRotations[index] = Quaternion.LookRotation(forward, hit.normal);

            // Suavizar posición
            ikTarget.position = Vector3.SmoothDamp(
                ikTarget.position,
                targetPositions[index],
                ref footVelocities[index],
                positionSmoothTime
            );

            // Suavizar rotación
            ikTarget.rotation = Quaternion.Slerp(
                ikTarget.rotation,
                targetRotations[index],
                Time.deltaTime / rotationSmoothTime
            );
        }

        // Debug visual
        Debug.DrawRay(rayOrigin, Vector3.down * rayDistance, Color.red);
        if (hit.collider != null)
        {
            Debug.DrawRay(hit.point, hit.normal * 0.5f, Color.green);
        }
    }
}