using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpineController_Avatar
{
    [Header("Configuración de Curvatura")]
    [Range(-45f, 45f)]
    public float maxBendAngle = 30f;
    public float bendSpeed = 2f;
    public AnimationCurve bendCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Distribución de Curvatura")]
    [Range(0f, 1f)] public float spineWeight = 0.4f;
    [Range(0f, 1f)] public float chestWeight = 0.6f;
    [Range(0f, 1f)] public float neckWeight = 0.2f;

    private ProceduralCreatureController_Avatar controller;
    private float currentBendAmount = 0f;
    private float targetBendAmount = 0f;

    // Rotaciones originales para poder resetear
    private Quaternion originalSpineRotation;
    private Quaternion originalChestRotation;
    private Quaternion originalNeckRotation;

    public void Initialize(ProceduralCreatureController_Avatar ctrl)
    {
        controller = ctrl;

        // Guardar rotaciones originales
        if (controller.spine != null)
            originalSpineRotation = controller.spine.localRotation;
        if (controller.chest != null)
            originalChestRotation = controller.chest.localRotation;
        if (controller.neck != null)
            originalNeckRotation = controller.neck.localRotation;
    }

    public void UpdateSpineBending()
    {
        // Determinar cantidad de curvatura objetivo
        switch (controller.currentMode)
        {
            case LocomotionMode.Biped:
                targetBendAmount = 0f;
                break;
            case LocomotionMode.Quadruped:
                targetBendAmount = 1f;
                break;
        }

        // Suavizar transición
        currentBendAmount = Mathf.MoveTowards(
            currentBendAmount,
            targetBendAmount,
            Time.deltaTime * bendSpeed
        );

        // Aplicar curvatura
        ApplySpineBend();
    }

    private void ApplySpineBend()
    {
        float currentAngle = maxBendAngle * currentBendAmount;

        // Aplicar a cada bone con su respectivo peso
        if (controller.spine != null)
        {
            float spineAngle = currentAngle * spineWeight;
            Quaternion bendRotation = Quaternion.AngleAxis(spineAngle, Vector3.right);
            controller.spine.localRotation = originalSpineRotation * bendRotation;
        }

        if (controller.chest != null)
        {
            float chestAngle = currentAngle * chestWeight;
            Quaternion bendRotation = Quaternion.AngleAxis(chestAngle, Vector3.right);
            controller.chest.localRotation = originalChestRotation * bendRotation;
        }

        if (controller.neck != null)
        {
            float neckAngle = currentAngle * neckWeight;
            Quaternion bendRotation = Quaternion.AngleAxis(neckAngle, Vector3.right);
            controller.neck.localRotation = originalNeckRotation * bendRotation;
        }
    }

    public void SetBendAmount(float amount)
    {
        targetBendAmount = Mathf.Clamp01(amount);
    }
}