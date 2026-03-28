using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class GenerativeLocomotion : MonoBehaviour
{
    // Enum para definir el modo de locomoción actual
    public enum LocomotionMode { Biped, Quadruped }

    [Header("Configuración General")]
    public LocomotionMode currentMode = LocomotionMode.Biped;

    [Header("Referencias de IK (Arrastrar desde Jerarquía)")]
    [SerializeField] private Transform hipBone;
    [SerializeField] private Transform leftFootTarget;
    [SerializeField] private Transform rightFootTarget;
    [SerializeField] private Transform leftArmTarget;
    [SerializeField] private Transform rightArmTarget;

    [Header("Parámetros de Locomoción")]
    [Tooltip("Pasos por segundo.")]
    public float stepFrequency = 2.0f;
    [Tooltip("Longitud de cada paso.")]
    public float stepLength = 0.4f;
    [Tooltip("Altura que levanta el pie en cada paso.")]
    public float stepHeight = 0.15f;

    [Header("Parámetros del Movimiento Corporal")]
    [Tooltip("Cuánto se desplaza la cadera lateralmente.")]
    public float hipSwayAmount = 0.03f;
    [Tooltip("Cuánto sube y baja el cuerpo al caminar.")]
    public float hipBobAmount = 0.02f;

    [Header("Parámetros de Brazos (Bípedo)")]
    public float armSwingAmount = 0.5f;

    // --- Variables Internas ---
    private float gaitPhase = 0f;
    private Vector3 initialHipPosition;
    private Vector3[] initialLimbPositions = new Vector3[4]; // 0:LF, 1:RF, 2:LA, 3:RA
    private bool[] isLimbInAction = new bool[4]; // Control de anulación para acciones

    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        // Guardamos las posiciones iniciales relativas para un comportamiento consistente
        initialHipPosition = hipBone.localPosition;
        initialLimbPositions[0] = leftFootTarget.localPosition;
        initialLimbPositions[1] = rightFootTarget.localPosition;
        initialLimbPositions[2] = leftArmTarget.localPosition;
        initialLimbPositions[3] = rightArmTarget.localPosition;
    }

    void Update()
    {
        // Avanzar el reloj de cadencia
        gaitPhase = (gaitPhase + Time.deltaTime * stepFrequency) % (2f * Mathf.PI);

        bool isMoving = agent.velocity.magnitude > 0.1f;

        if (isMoving)
        {
            // Ajustar frecuencia basada en velocidad real
            float actualSpeed = agent.velocity.magnitude;
            stepFrequency = actualSpeed / stepLength;

            gaitPhase = (gaitPhase + Time.deltaTime * stepFrequency) % (2f * Mathf.PI);
        }
        else
        {
            // Volver a posición idle gradualmente
            gaitPhase = Mathf.Lerp(gaitPhase, 0f, Time.deltaTime * 2f);

            float breathe = Mathf.Sin(Time.time * 3f) * 0.005f;
            hipBone.localPosition = initialHipPosition + new Vector3(0, breathe, 0);
        }

        // --- MOVIMIENTO DE PIERNAS ---
        CalculateLegMovement();

        // --- MOVIMIENTO DE BRAZOS (Depende del modo) ---
        if (currentMode == LocomotionMode.Biped)
        {
            CalculateBipedArmMovement();
        }
        else // Quadruped
        {
            CalculateQuadrupedArmMovement();
        }

        // --- MOVIMIENTO DEL CUERPO ---
        CalculateBodyMovement();
    }

    private void CalculateLegMovement()
    {
        // Pierna Izquierda
        if (!isLimbInAction[0])
        {
            float leftPhase = gaitPhase;
            float z = Mathf.Sin(leftPhase) * stepLength * 0.5f;

            // Movimiento Y más natural (solo cuando el pie se levanta)
            float yPhase = Mathf.Sin(leftPhase);
            float y = yPhase > 0 ? yPhase * stepHeight : 0f;

            leftFootTarget.localPosition = Vector3.Lerp(
                leftFootTarget.localPosition,
                initialLimbPositions[0] + new Vector3(0, y, z),
                Time.deltaTime * 10f // Suavizado
            );
        }

        // Pierna Derecha (desfasada)
        if (!isLimbInAction[1])
        {
            float rightPhase = gaitPhase + Mathf.PI; 
            float z = Mathf.Sin(rightPhase) * stepLength * 0.5f;

            // Movimiento Y más natural (solo cuando el pie se levanta)
            float yPhase = Mathf.Sin(rightPhase);
            float y = yPhase > 0 ? yPhase * stepHeight : 0f;
            rightFootTarget.localPosition = Vector3.Lerp(
                rightFootTarget.localPosition,
                initialLimbPositions[1] + new Vector3(0, y, z),
                Time.deltaTime * 10f // Suavizado
            );
        }
    }

    private void CalculateBipedArmMovement()
    {
        // Brazo Izquierdo (opuesto a la pierna izquierda)
        if (!isLimbInAction[2])
        {
            float armPhase = gaitPhase + Mathf.PI;
            float z = Mathf.Sin(armPhase) * armSwingAmount;
            leftArmTarget.localPosition = initialLimbPositions[2] + new Vector3(0, 0, z);
        }

        // Brazo Derecho (opuesto a la pierna derecha)
        if (!isLimbInAction[3])
        {
            float armPhase = gaitPhase;
            float z = Mathf.Sin(armPhase) * armSwingAmount;
            rightArmTarget.localPosition = initialLimbPositions[3] + new Vector3(0, 0, z);
        }
    }

    private void CalculateQuadrupedArmMovement()
    {
        // Los brazos actúan como piernas delanteras
        // Brazo Izquierdo (en fase con la pierna derecha para un trote)
        if (!isLimbInAction[2])
        {
            float phase = gaitPhase + Mathf.PI;
            float z = Mathf.Sin(phase) * stepLength;
            float y = Mathf.Max(0f, Mathf.Cos(phase)) * stepHeight;
            leftArmTarget.localPosition = initialLimbPositions[2] + new Vector3(0, y, z);
        }

        // Brazo Derecho (en fase con la pierna izquierda)
        if (!isLimbInAction[3])
        {
            float phase = gaitPhase;
            float z = Mathf.Sin(phase) * stepLength;
            float y = Mathf.Max(0f, Mathf.Cos(phase)) * stepHeight;
            rightArmTarget.localPosition = initialLimbPositions[3] + new Vector3(0, y, z);
        }
    }

    private void CalculateBodyMovement()
    {
        float hipSway = -Mathf.Sin(gaitPhase) * hipSwayAmount;
        float hipBob = (Mathf.Cos(gaitPhase * 2f) * -1f + 1f) * 0.5f * hipBobAmount;

        // NUEVO: Rotación del torso
        float spineRotation = Mathf.Sin(gaitPhase) * 2f; // Grados

        hipBone.localPosition = initialHipPosition + new Vector3(hipSway, hipBob, 0);
        hipBone.localRotation = Quaternion.Euler(0, spineRotation, 0);
    }

    // --- API Pública para la IA ---

    public void SetLocomotionParameters(float frequency, float length, LocomotionMode mode)
    {
        this.stepFrequency = frequency;
        this.stepLength = length;
        this.currentMode = mode;
    }

    public void StopMovement()
    {
        this.stepFrequency = 0f;
    }

    // Activa una acción de ataque procedural
    public void TriggerAttackAction(int limbIndex, Transform attackTarget, float duration)
    {
        if (limbIndex < 0 || limbIndex >= 4 || isLimbInAction[limbIndex]) return;

        Transform limbTarget;
        switch (limbIndex)
        {
            case 2: limbTarget = leftArmTarget; break;
            case 3: limbTarget = rightArmTarget; break;
            // Podrías añadir ataques con las piernas si quisieras
            default: return;
        }

        StartCoroutine(PerformAttackCoroutine(limbIndex, limbTarget, attackTarget, duration));
    }

    private IEnumerator PerformAttackCoroutine(int limbIndex, Transform limbIKTarget, Transform attackTarget, float duration)
    {
        isLimbInAction[limbIndex] = true;
        Vector3 originalPos = limbIKTarget.localPosition;

        // Fase de ataque
        float halfDuration = duration / 2f;
        for (float t = 0; t < halfDuration; t += Time.deltaTime)
        {
            Vector3 targetPos = transform.InverseTransformPoint(attackTarget.position);
            limbIKTarget.localPosition = Vector3.Lerp(originalPos, targetPos, t / halfDuration);
            yield return null;
        }

        // Fase de retorno
        for (float t = 0; t < halfDuration; t += Time.deltaTime)
        {
            limbIKTarget.localPosition = Vector3.Lerp(limbIKTarget.localPosition, originalPos, t / halfDuration);
            yield return null;
        }

        limbIKTarget.localPosition = originalPos;
        isLimbInAction[limbIndex] = false;
    }
}