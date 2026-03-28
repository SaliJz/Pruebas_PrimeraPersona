using UnityEngine;

/// <summary>
/// Maneja el estado del cursor de forma independiente.
/// </summary>
public class CursorManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool lockCursorOnStart = true;

    private void Start()
    {
        if (lockCursorOnStart)
        {
            LockCursor();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
        }
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
        }
    }

    /// <summary>
    /// Bloquea y oculta el cursor.
    /// </summary>
    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// Desbloquea y muestra el cursor.
    /// </summary>
    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public bool IsCursorLocked => Cursor.lockState == CursorLockMode.Locked;
}