using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BreathingSystem : MonoBehaviour
{
    [Header("Configuración de Respiración")]
    public Transform chestBone;
    public float breathingRate = 0.3f;
    public float breathingIntensity = 0.02f;

    [Header("Micro-movimientos")]
    public float idleNoiseFrequency = 0.1f;
    public float idleNoiseAmplitude = 0.005f;

    private Vector3 originalChestScale;
    private Vector3 originalChestPosition;

    private void Start()
    {
        if (chestBone != null)
        {
            originalChestScale = chestBone.localScale;
            originalChestPosition = chestBone.localPosition;
        }
    }

    private void Update()
    {
        ApplyBreathing();
        ApplyIdleNoise();
    }

    private void ApplyBreathing()
    {
        if (chestBone == null) return;

        // Ciclo de respiración usando seno
        float breathCycle = Mathf.Sin(Time.time * breathingRate * 2f * Mathf.PI);
        float breathAmount = (breathCycle + 1f) * 0.5f; // Normalizar a 0-1

        // Aplicar expansión del pecho
        Vector3 scaleModification = originalChestScale + Vector3.one * (breathAmount * breathingIntensity);
        chestBone.localScale = scaleModification;
    }

    private void ApplyIdleNoise()
    {
        if (chestBone == null) return;

        // Ruido Perlin para micro-movimientos naturales
        float noiseX = Mathf.PerlinNoise(Time.time * idleNoiseFrequency, 0f) - 0.5f;
        float noiseY = Mathf.PerlinNoise(0f, Time.time * idleNoiseFrequency) - 0.5f;
        float noiseZ = Mathf.PerlinNoise(Time.time * idleNoiseFrequency, Time.time * idleNoiseFrequency) - 0.5f;

        Vector3 noiseOffset = new Vector3(noiseX, noiseY, noiseZ) * idleNoiseAmplitude;
        chestBone.localPosition = originalChestPosition + noiseOffset;
    }
}