using UnityEngine;

/// <summary>
/// Servicio de entrada del jugador. Abstrae el sistema de input.
/// </summary>
public interface IPlayerInputService
{
    public Vector2 MovementInput { get; }
    public Vector2 LookInput { get; }
    public bool IsSprintPressed { get; }
    public bool IsJumpPressed { get; }
    public bool IsSwitchCameraPressed { get; }
}