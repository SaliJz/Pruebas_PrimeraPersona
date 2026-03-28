using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LookAtController_Avatar
{
    [Header("Configuración de Seguimiento")]
    public Transform target;
    [Range(0f, 1f)] public float headWeight = 0.8f;
    [Range(0f, 1f)] public float neckWeight = 0.4f;

    [Header("Limitaciones")]
    public float maxLookAngle = 80f;
    public float lookSpeed = 3f;
    public float smoothTime = 0.2f;

    private ProceduralCreatureController_Avatar controller;
    private Vector3 currentLookDirection;
    private Vector3 lookVelocity;

    // Rotaciones originales
    private Quaternion originalHeadRotation;
    private Quaternion originalNeckRotation;

    public void Initialize(ProceduralCreatureController_Avatar ctrl)
    {
        controller = ctrl;
        currentLookDirection = ctrl.transform.forward;

        // Guardar rotaciones originales
        if (controller.head != null)
            originalHeadRotation = controller.head.localRotation;
        if (controller.neck != null)
            originalNeckRotation = controller.neck.localRotation;
    }

    public void UpdateLookAt()
    {
        if (target == null || controller.head == null) return;

        Vector3 targetDirection = (target.position - controller.head.position).normalized;
        float angleToTarget = Vector3.Angle(controller.transform.forward, targetDirection);

        if (angleToTarget <= maxLookAngle)
        {
            // Suavizar dirección
            currentLookDirection = Vector3.SmoothDamp(
                currentLookDirection,
                targetDirection,
                ref lookVelocity,
                smoothTime
            );

            ApplyLookAt();
        }
    }

    private void ApplyLookAt()
    {
        // Calcular rotación hacia el objetivo
        Quaternion targetLookRotation = Quaternion.LookRotation(currentLookDirection);

        // Aplicar a cabeza
        if (controller.head != null)
        {
            Quaternion headTargetRotation = Quaternion.Lerp(
                originalHeadRotation,
                targetLookRotation,
                headWeight
            );

            controller.head.rotation = Quaternion.Slerp(
                controller.head.rotation,
                headTargetRotation,
                Time.deltaTime * lookSpeed
            );
        }

        // Aplicar a cuello
        if (controller.neck != null)
        {
            Quaternion neckTargetRotation = Quaternion.Lerp(
                originalNeckRotation,
                targetLookRotation,
                neckWeight
            );

            controller.neck.rotation = Quaternion.Slerp(
                controller.neck.rotation,
                neckTargetRotation,
                Time.deltaTime * lookSpeed
            );
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}