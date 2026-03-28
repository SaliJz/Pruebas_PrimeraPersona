using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LookAtController
{
    [Header("Bones de Seguimiento")]
    public Transform headBone;
    public Transform neckBone;
    public Transform[] upperSpineBones; // Bones del torso superior

    [Header("Configuración de Seguimiento")]
    public Transform target; // Objetivo a seguir (usualmente el jugador)
    public float headWeight = 1f;
    public float neckWeight = 0.7f;
    public float spineWeight = 0.3f;

    [Header("Limitaciones")]
    public float maxLookAngle = 90f;
    public float lookSpeed = 3f;

    [Header("Suavizado")]
    public float smoothTime = 0.2f;

    private Vector3 currentLookDirection;
    private Vector3 lookVelocity;
    private ProceduralCreatureController controller;

    public void Initialize(ProceduralCreatureController ctrl)
    {
        controller = ctrl;
        currentLookDirection = ctrl.transform.forward;
    }

    public void UpdateLookAt()
    {
        if (target == null) return;

        // Calcular dirección hacia el objetivo
        Vector3 targetDirection = (target.position - headBone.position).normalized;

        // Verificar si el objetivo está dentro del rango de visión
        float angleToTarget = Vector3.Angle(controller.transform.forward, targetDirection);

        if (angleToTarget <= maxLookAngle)
        {
            // Suavizar la dirección de mirada
            currentLookDirection = Vector3.SmoothDamp(
                currentLookDirection,
                targetDirection,
                ref lookVelocity,
                smoothTime
            );

            // Aplicar rotaciones de seguimiento
            ApplyLookAt();
        }
    }

    private void ApplyLookAt()
    {
        // Aplicar rotación a la cabeza
        if (headBone != null)
        {
            Quaternion headLookRotation = Quaternion.LookRotation(currentLookDirection);
            headBone.rotation = Quaternion.Slerp(
                headBone.rotation,
                headLookRotation,
                Time.deltaTime * lookSpeed * headWeight
            );
        }

        // Aplicar rotación al cuello
        if (neckBone != null)
        {
            Quaternion neckLookRotation = Quaternion.LookRotation(currentLookDirection);
            neckBone.rotation = Quaternion.Slerp(
                neckBone.rotation,
                neckLookRotation,
                Time.deltaTime * lookSpeed * neckWeight
            );
        }

        // Aplicar rotación sutil a los bones del torso superior
        if (upperSpineBones != null)
        {
            foreach (Transform spineBone in upperSpineBones)
            {
                if (spineBone == null) continue;

                Quaternion spineLookRotation = Quaternion.LookRotation(currentLookDirection);
                spineBone.rotation = Quaternion.Slerp(
                    spineBone.rotation,
                    spineLookRotation,
                    Time.deltaTime * lookSpeed * spineWeight
                );
            }
        }
    }

    // Método para cambiar el objetivo dinámicamente
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}