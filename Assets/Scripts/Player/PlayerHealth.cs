using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Gestiona la salud del jugador e implementa el contrato IDamageable.
/// </summary>
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;

    [Header("Camera Shake")]
    [SerializeField] private NoiseSettings damageShakeProfile;
    [SerializeField] private float shakeForce = 1f;

    [Header("Dependencies")]
    [SerializeField] private GameObject visualModel;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private CinemachineImpulseSource impulseSource;

    private int currentHealth;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        GatherDependencies();
        ValidateDependencies();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        PlayerEvents.InvokeHealthChanged(currentHealth, maxHealth);
    }

#if UNITY_EDITOR
    private void Update()
    {
        // Input de debug solo en editor
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(25);
        }

        if (isDead && Input.GetKeyDown(KeyCode.R))
        {
            Revive();
        }
    }
#endif

    /// <summary>
    /// Aplica daño al jugador.
    /// </summary>
    /// <param name="damage">Cantidad de daño a aplicar</param>
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log($"Jugador recibió {damage} de daño. Salud: {currentHealth}/{maxHealth}");

        PlayerEvents.InvokeHealthChanged(currentHealth, maxHealth);

        TriggerCameraShake();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Cura al jugador.
    /// </summary>
    /// <param name="amount">Cantidad de salud a restaurar</param>
    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        PlayerEvents.InvokeHealthChanged(currentHealth, maxHealth);
    }

    /// <summary>
    /// Mata al jugador.
    /// </summary>
    private void Die()
    {
        if (isDead) return;

        isDead = true;

        DisablePlayerComponents();

        PlayerEvents.InvokePlayerDied();

        Debug.Log("Jugador ha muerto");
    }

    /// <summary>
    /// Revive al jugador.
    /// </summary>
    public void Revive()
    {
        if (!isDead) return;

        currentHealth = maxHealth;
        isDead = false;

        EnablePlayerComponents();

        PlayerEvents.InvokePlayerRevived();
        PlayerEvents.InvokeHealthChanged(currentHealth, maxHealth);

        Debug.Log("Jugador ha revivido");
    }

    /// <summary>
    /// Dispara el efecto de shake de cámara.
    /// </summary>
    private void TriggerCameraShake()
    {
        if (impulseSource == null || damageShakeProfile == null) return;

        impulseSource.ImpulseDefinition.ImpulseShape =
            CinemachineImpulseDefinition.ImpulseShapes.Explosion;
        impulseSource.ImpulseDefinition.RawSignal = damageShakeProfile;
        impulseSource.GenerateImpulseWithForce(shakeForce);
    }

    private void DisablePlayerComponents()
    {
        if (playerMovement != null) playerMovement.enabled = false;
        if (characterController != null) characterController.enabled = false;
        if (visualModel != null) visualModel.SetActive(false);
    }

    private void EnablePlayerComponents()
    {
        if (visualModel != null) visualModel.SetActive(true);
        if (characterController != null) characterController.enabled = true;
        if (playerMovement != null) playerMovement.enabled = true;
    }

    private void GatherDependencies()
    {
        if (impulseSource == null)
            impulseSource = GetComponent<CinemachineImpulseSource>();

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (visualModel == null && transform.childCount > 0)
            visualModel = transform.GetChild(0).gameObject;
    }

    private void ValidateDependencies()
    {
        if (impulseSource == null)
            Debug.LogWarning($"{nameof(PlayerHealth)}: CinemachineImpulseSource no encontrado", this);

        if (playerMovement == null)
            Debug.LogError($"{nameof(PlayerHealth)}: PlayerMovement no encontrado", this);

        if (characterController == null)
            Debug.LogError($"{nameof(PlayerHealth)}: CharacterController no encontrado", this);

        if (visualModel == null)
            Debug.LogError($"{nameof(PlayerHealth)}: VisualModel no asignado", this);
    }
}