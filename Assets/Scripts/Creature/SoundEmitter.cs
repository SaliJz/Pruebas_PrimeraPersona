using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    private AI_PerceptionSystem aiPerception;

    private void Start()
    {
        aiPerception = Object.FindFirstObjectByType<AI_PerceptionSystem>();
    }

    public void EmitSound(float intensity)
    {
        if (aiPerception != null)
        {
            aiPerception.RegisterStimulus(new SoundStimulus(transform.position, intensity));
            Debug.Log($"Sonido emitido en {transform.position} con intensidad {intensity}");
        }
        else
        {
            Debug.LogWarning("SoundEmitter no pudo encontrar un AI_PerceptionSystem en la escena.");
        }
    }
}