using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Controla el zoom de la cámara en tercera persona.
/// </summary>
[RequireComponent(typeof(CinemachineThirdPersonFollow))]
public class CameraZoom : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private float maxDistance = 6f;
    [SerializeField] private float smoothTime = 0.1f;

    private CinemachineThirdPersonFollow thirdPersonFollow;
    private float targetDistance;
    private float currentVelocity;

    private void Awake()
    {
        thirdPersonFollow = GetComponent<CinemachineThirdPersonFollow>();

        if (thirdPersonFollow == null)
        {
            Debug.LogError($"{nameof(CameraZoom)}: CinemachineThirdPersonFollow no encontrado", this);
            enabled = false;
            return;
        }

        targetDistance = thirdPersonFollow.CameraDistance;
    }

    private void Update()
    {
        ProcessZoomInput();
        ApplySmoothZoom();
    }

    /// <summary>
    /// Procesa el input de zoom del mouse wheel.
    /// </summary>
    private void ProcessZoomInput()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");

        if (scrollInput != 0f)
        {
            targetDistance -= scrollInput * zoomSpeed;
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }
    }

    /// <summary>
    /// Aplica el zoom de forma suave.
    /// </summary>
    private void ApplySmoothZoom()
    {
        float smoothedDistance = Mathf.SmoothDamp(
            thirdPersonFollow.CameraDistance,
            targetDistance,
            ref currentVelocity,
            smoothTime
        );

        thirdPersonFollow.CameraDistance = smoothedDistance;
    }

    /// <summary>
    /// Establece la distancia de zoom directamente.
    /// </summary>
    public void SetZoomDistance(float distance)
    {
        targetDistance = Mathf.Clamp(distance, minDistance, maxDistance);
    }
}