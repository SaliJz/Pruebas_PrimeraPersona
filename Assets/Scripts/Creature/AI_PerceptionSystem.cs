using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AI_PerceptionSystem : MonoBehaviour
{
    public AI_Configuration config;
    private List<Stimulus> stimuli = new List<Stimulus>();
    public Stimulus CurrentHighestThreat { get; private set; }
    private Transform playerTarget;

    private void Awake()
    {
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        // Limpiar estímulos viejos para no saturar la memoria
        stimuli.RemoveAll(s => Time.time - s.CreationTime > config.memoryDuration);

        // Simulación de la visión
        DetectVisualStimuli();

        // Evaluar la amenaza principal
        EvaluateThreats();
    }

    public void RegisterStimulus(Stimulus stimulus)
    {
        // Evitar registrar estímulos duplicados o muy cercanos en el mismo instante
        if (!stimuli.Any(s => Vector3.Distance(s.Position, stimulus.Position) < 0.5f))
        {
            stimuli.Add(stimulus);
        }
    }

    private void DetectVisualStimuli()
    {
        if (playerTarget == null) return;

        // 1. Comprobación de distancia: ¿Está el jugador lo suficientemente cerca para ser visto?
        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);
        if (distanceToPlayer > config.sightRange)
        {
            return; // El jugador está demasiado lejos.
        }

        // 2. Comprobación de ángulo: ¿Está el jugador dentro del cono de visión?
        Vector3 directionToPlayer = (playerTarget.position - transform.position).normalized;
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);
        if (angleToPlayer > config.sightAngle / 2)
        {
            return; // El jugador está fuera del ángulo de visión.
        }

        // 3. Comprobación de línea de visión (Raycast): ¿Hay un muro u obstáculo en medio?
        RaycastHit hit;
        // Lanzamos un rayo desde los "ojos" de la IA hacia el jugador.
        if (Physics.Raycast(transform.position, directionToPlayer, out hit, config.sightRange))
        {
            // Si el rayo golpea algo que tiene el tag "Player", entonces la línea de visión está despejada.
            if (hit.collider.CompareTag("Player"))
            {
                // ¡Visto! Registramos un estímulo visual con máxima intensidad.
                RegisterStimulus(new VisualStimulus(playerTarget, playerTarget.position, 100f));
            }
        }
    }

    private void EvaluateThreats()
    {
        if (stimuli.Count == 0)
        {
            CurrentHighestThreat = null;
            return;
        }

        // El estímulo más reciente y más intenso tiene prioridad
        CurrentHighestThreat = stimuli.OrderByDescending(s => s.Intensity)
                                      .ThenByDescending(s => s.CreationTime)
                                      .First();
    }

    // Dentro de AI_PerceptionSystem.cs
    public void ClearStimulus(Stimulus stimulus)
    {
        stimuli.Remove(stimulus);
    }
}
