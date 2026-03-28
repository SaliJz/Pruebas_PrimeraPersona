using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Gestiona el cambio entre cámaras de primera y tercera persona.
/// </summary>
public class CameraSwitcher : MonoBehaviour
{
    [Header("Cameras")]
    [Tooltip("Cámara de primera persona")]
    [SerializeField] private CinemachineCamera firstPersonCamera;

    [Tooltip("Cámara de tercera persona")]
    [SerializeField] private CinemachineCamera thirdPersonCamera;

    [Header("Priority Settings")]
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;

    [Header("Dependencies")]
    [SerializeField] private UnityInputService inputService;

    private bool isFirstPerson = false;

    /// <summary>
    /// Obtiene si la cámara actual está en primera persona.
    /// </summary>
    public bool IsFirstPerson => isFirstPerson;

    private void Awake()
    {
        ValidateDependencies();
    }

    private void Start()
    {
        SetCameraMode(false);
    }

    private void Update()
    {
        if (inputService != null && inputService.IsSwitchCameraPressed)
        {
            ToggleCameraMode();
        }
    }

    /// <summary>
    /// Alterna entre primera y tercera persona.
    /// </summary>
    public void ToggleCameraMode()
    {
        SetCameraMode(!isFirstPerson);
    }

    /// <summary>
    /// Establece el modo de cámara específico.
    /// </summary>
    /// <param name="firstPerson">True para primera persona, false para tercera</param>
    public void SetCameraMode(bool firstPerson)
    {
        isFirstPerson = firstPerson;

        if (isFirstPerson)
        {
            firstPersonCamera.Priority = activePriority;
            thirdPersonCamera.Priority = inactivePriority;
        }
        else
        {
            thirdPersonCamera.Priority = activePriority;
            firstPersonCamera.Priority = inactivePriority;
        }

        // Disparar evento para desacoplar
        PlayerEvents.InvokeCameraModeChanged(isFirstPerson);

        Debug.Log($"Modo de cámara: {(isFirstPerson ? "Primera Persona" : "Tercera Persona")}");
    }

    private void ValidateDependencies()
    {
        if (firstPersonCamera == null)
            Debug.LogError($"{nameof(CameraSwitcher)}: Falta asignar firstPersonCamera", this);

        if (thirdPersonCamera == null)
            Debug.LogError($"{nameof(CameraSwitcher)}: Falta asignar thirdPersonCamera", this);

        if (inputService == null)
            Debug.LogError($"{nameof(CameraSwitcher)}: Falta asignar inputService", this);
    }
}