using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpineController
{
    [Header("Bones de la Columna")]
    public Transform[] spineBones; // Array de todos los bones de la columna

    [Header("Configuración de Curvatura")]
    [Range(-90f, 90f)]
    public float maxBendAngle = 45f;
    public AnimationCurve bendCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Suavizado")]
    public float bendSpeed = 2f;

    private float currentBendAmount = 0f;
    private float targetBendAmount = 0f;
    private ProceduralCreatureController controller;

    public void Initialize(ProceduralCreatureController ctrl)
    {
        controller = ctrl;
    }

    public void UpdateSpineBending()
    {
        // Determinar cantidad de curvatura según el modo de locomoción
        switch (controller.currentMode)
        {
            case LocomotionMode.Biped:
                targetBendAmount = 0f; // Erguido
                break;
            case LocomotionMode.Quadruped:
                targetBendAmount = 1f; // Completamente curvado
                break;
            case LocomotionMode.Transition:
                // Valor interpolado durante transición
                break;
        }

        // Suavizar la transición
        currentBendAmount = Mathf.MoveTowards(
            currentBendAmount,
            targetBendAmount,
            Time.deltaTime * bendSpeed
        );

        // Aplicar curvatura a cada bone de la columna
        ApplySpineBend();
    }

    private void ApplySpineBend()
    {
        if (spineBones == null || spineBones.Length == 0) return;

        for (int i = 0; i < spineBones.Length; i++)
        {
            if (spineBones[i] == null) continue;

            // Calcular el peso de este bone en la curva (normalizado 0-1)
            float normalizedPosition = (float)i / (spineBones.Length - 1);

            // Aplicar la curva de animación
            float curveWeight = bendCurve.Evaluate(normalizedPosition);

            // Calcular el ángulo de rotación para este bone
            float angleForThisBone = maxBendAngle * currentBendAmount * curveWeight;

            // Aplicar rotación local (rotación hacia adelante para curvatura)
            Quaternion targetRotation = Quaternion.AngleAxis(angleForThisBone, Vector3.right);

            // Aplicar la rotación manteniendo la rotación base
            spineBones[i].localRotation = targetRotation * spineBones[i].localRotation;
        }
    }

    // Método público para forzar una cantidad específica de curvatura
    public void SetBendAmount(float amount)
    {
        targetBendAmount = Mathf.Clamp01(amount);
    }
}