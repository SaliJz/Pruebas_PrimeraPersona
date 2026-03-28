using UnityEngine;

/// <summary>
/// Controla el movimiento del jugador con soporte para primera y tercera persona.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float gravity = -15.0f;
    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float accelerationTime = 0.1f;

    [Header("Rotation (Third Person)")]
    //[SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float rotationSmoothTime = 0.12f;

    [Header("Rotation (First Person)")]
    [Tooltip("Pivote de la cámara en primera persona")]
    [SerializeField] private Transform firstPersonCameraRoot;
    [SerializeField] private float mouseSensitivity = 1.0f;

    [Header("Camera Limits")]
    [SerializeField] private float maxLookAngle = 89f;
    [SerializeField] private float minLookAngle = -89f;

    [Header("Dependencies")]
    [SerializeField] private UnityInputService inputService;
    [SerializeField] private CursorManager cursorManager;
    [SerializeField] private SoundEmitter soundEmitter;
    [SerializeField] private Transform cameraReference;

    private CharacterController controller;
    private float verticalVelocity;
    private float rotationVelocity;
    private float cameraPitch;
    private float currentSpeed;
    private float speedVelocity;
    private bool isFirstPersonMode;

    public bool IsGrounded => controller.isGrounded;
    public bool IsMoving => controller.velocity.magnitude > 0.1f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        ValidateDependencies();

        PlayerEvents.OnCameraModeChanged += HandleCameraModeChanged;
    }

    private void OnDestroy()
    {
        PlayerEvents.OnCameraModeChanged -= HandleCameraModeChanged;
    }

    private void Start()
    {
        if (cameraReference == null)
        {
            if (Camera.main != null)
            {
                cameraReference = Camera.main.transform;
            }
            else
            {
                Debug.LogWarning($"{nameof(PlayerMovement)}: No se encontró Main Camera. Asigna manualmente cameraReference.");
            }
        }
    }

    private void Update()
    {
        if (inputService == null) return;

        ProcessMovement();
        ProcessRotation();
    }

    /// <summary>
    /// Procesa el movimiento del jugador.
    /// </summary>
    private void ProcessMovement()
    {
        Vector2 input = inputService.MovementInput;
        bool isRunning = inputService.IsSprintPressed;
        bool isJumping = inputService.IsJumpPressed;

        // Calcular velocidad objetivo con suavizado
        float targetSpeed = CalculateTargetSpeed(input, isRunning);
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedVelocity, accelerationTime);

        // Determinar dirección de movimiento
        Vector3 moveDirection = CalculateMoveDirection(input);

        // Aplicar gravedad y salto
        ApplyGravityAndJump(isJumping);

        // Aplicar movimiento
        Vector3 finalMove = moveDirection.normalized * currentSpeed;
        finalMove.y = verticalVelocity;
        controller.Move(finalMove * Time.deltaTime);

        // Rotar en tercera persona hacia la dirección de movimiento
        if (!isFirstPersonMode && moveDirection.magnitude > 0.1f)
        {
            RotateTowardsMovementSmooth(moveDirection);
        }

        // Audio de pasos
        HandleFootsteps(currentSpeed, input.magnitude);
    }

    /// <summary>
    /// Procesa la rotación de la cámara.
    /// </summary>
    private void ProcessRotation()
    {
        if (!isFirstPersonMode || cursorManager == null || !cursorManager.IsCursorLocked)
            return;

        Vector2 lookInput = inputService.LookInput;

        // Rotación horizontal del cuerpo (Yaw)
        float yawRotation = lookInput.x * mouseSensitivity;
        transform.Rotate(Vector3.up * yawRotation);

        // Rotación vertical de la cámara (Pitch)
        cameraPitch -= lookInput.y * mouseSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, minLookAngle, maxLookAngle);

        if (firstPersonCameraRoot != null)
        {
            firstPersonCameraRoot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }
    }

    /// <summary>
    /// Calcula la velocidad objetivo según el input y estado de sprint.
    /// </summary>
    private float CalculateTargetSpeed(Vector2 input, bool isRunning)
    {
        if (input.magnitude < 0.1f) return 0f;
        return isRunning ? runSpeed : walkSpeed;
    }

    /// <summary>
    /// Calcula la dirección de movimiento según el modo de cámara.
    /// </summary>
    private Vector3 CalculateMoveDirection(Vector2 input)
    {
        if (input.magnitude < 0.1f) return Vector3.zero;

        if (isFirstPersonMode)
        {
            // Primera persona: relativo al cuerpo del jugador
            Vector3 direction = transform.right * input.x + transform.forward * input.y;
            return direction;
        }
        else
        {
            // Tercera persona: relativo a la cámara
            if (cameraReference == null) 
            {
                Debug.LogWarning($"{nameof(PlayerMovement)}: cameraReference no asignado. Movimiento deshabilitado.");
                return Vector3.zero;
            }

            // Obtener los ejes de la cámara
            Vector3 forward = cameraReference.forward;
            Vector3 right = cameraReference.right;

            // Proyectar al plano horizontal
            forward.y = 0f;
            right.y = 0f;
            
            // Normalizar
            forward.Normalize();
            right.Normalize();

            // Calcular dirección de movimiento relativa a la cámara
            return forward * input.y + right * input.x;
        }
    }

    /// <summary>
    /// Aplica gravedad y procesa el salto.
    /// </summary>
    private void ApplyGravityAndJump(bool jumpPressed)
    {
        if (controller.isGrounded)
        {
            // Mantener al personaje pegado al suelo
            if (verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            // Procesar salto
            if (jumpPressed)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        // Aplicar gravedad constantemente
        verticalVelocity += gravity * Time.deltaTime;
    }

    /// <summary>
    /// Rota suavemente al jugador hacia la dirección de movimiento (TPS).
    /// </summary>
    private void RotateTowardsMovementSmooth(Vector3 direction)
    {
        if (direction.magnitude < 0.1f) return;

        // Calcular ángulo objetivo basado en la dirección de movimiento
        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        // Suavizar la rotación
        float smoothAngle = Mathf.SmoothDampAngle(
            transform.eulerAngles.y,
            targetAngle,
            ref rotationVelocity,
            rotationSmoothTime
        );

        // Aplicar rotación
        transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
    }

    /// <summary>
    /// Gestiona los sonidos de pasos.
    /// </summary>
    private void HandleFootsteps(float currentSpeed, float inputMagnitude)
    {
        if (soundEmitter == null || !soundEmitter.enabled) return;
        if (!controller.isGrounded || inputMagnitude < 0.1f) return;

        float intensity = currentSpeed > walkSpeed * 1.2f ? 60f : 15f;
        soundEmitter.EmitSound(intensity);
    }

    /// <summary>
    /// Maneja el evento de cambio de modo de cámara.
    /// </summary>
    private void HandleCameraModeChanged(bool isFirstPerson)
    {
        isFirstPersonMode = isFirstPerson;

        if (!isFirstPersonMode)
        {
            // Resetear pitch al salir de primera persona
            cameraPitch = 0f;
            if (firstPersonCameraRoot != null)
            {
                firstPersonCameraRoot.localRotation = Quaternion.identity;
            }
        }
    }

    #region Public API

    /// <summary>
    /// Teletransporta al jugador a una posición.
    /// </summary>
    public void Teleport(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
        verticalVelocity = 0f;
    }

    /// <summary>
    /// Establece la velocidad de movimiento directamente.
    /// </summary>
    public void SetWalkSpeed(float speed)
    {
        walkSpeed = Mathf.Max(0f, speed);
    }

    /// <summary>
    /// Establece la velocidad de sprint.
    /// </summary>
    public void SetRunSpeed(float speed)
    {
        runSpeed = Mathf.Max(walkSpeed, speed);
    }

    #endregion

    private void ValidateDependencies()
    {
        if (controller == null)
            Debug.LogError($"{nameof(PlayerMovement)}: Falta CharacterController", this);

        if (inputService == null)
            Debug.LogError($"{nameof(PlayerMovement)}: Falta inputService", this);

        if (firstPersonCameraRoot == null)
            Debug.LogError($"{nameof(PlayerMovement)}: Falta firstPersonCameraRoot", this);

        if (cameraReference == null)
            Debug.LogWarning($"{nameof(PlayerMovement)}: cameraReference no asignado. Se intentará buscar Main Camera.", this);
    }
}