using UnityEngine;

/// <summary>
/// Implementación del servicio de input.
/// </summary>
public class UnityInputService : MonoBehaviour, IPlayerInputService
{
    [Header("Input Keys")]
    [SerializeField] private KeyCode sprintKey = KeyCode.LeftShift;
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;
    [SerializeField] private KeyCode switchCameraKey = KeyCode.C;

    public Vector2 MovementInput => new Vector2(
        Input.GetAxis("Horizontal"),
        Input.GetAxis("Vertical")
    );

    public Vector2 LookInput => new Vector2(
        Input.GetAxis("Mouse X"),
        Input.GetAxis("Mouse Y")
    );

    public bool IsSprintPressed => Input.GetKey(sprintKey);
    public bool IsJumpPressed => Input.GetKeyDown(jumpKey);
    public bool IsSwitchCameraPressed => Input.GetKeyDown(switchCameraKey);
}