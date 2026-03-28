using System;
using UnityEngine;

/// <summary>
/// Eventos globales del jugador para desacoplar componentes.
/// </summary>
public static class PlayerEvents
{
    /// <summary>
    /// Se dispara cuando cambia el modo de cámara.
    /// </summary>
    public static event Action<bool> OnCameraModeChanged;

    /// <summary>
    /// Se dispara cuando el jugador recibe daño.
    /// </summary>
    public static event Action<int, int> OnHealthChanged;

    /// <summary>
    /// Se dispara cuando el jugador muere.
    /// </summary>
    public static event Action OnPlayerDied;

    /// <summary>
    /// Se dispara cuando el jugador revive.
    /// </summary>
    public static event Action OnPlayerRevived;

    public static void InvokeCameraModeChanged(bool isFirstPerson)
        => OnCameraModeChanged?.Invoke(isFirstPerson);

    public static void InvokeHealthChanged(int current, int max)
        => OnHealthChanged?.Invoke(current, max);

    public static void InvokePlayerDied()
        => OnPlayerDied?.Invoke();

    public static void InvokePlayerRevived()
        => OnPlayerRevived?.Invoke();
}