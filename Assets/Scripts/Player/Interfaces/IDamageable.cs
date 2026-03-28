using UnityEngine;

/// <summary>
/// Contrato para componentes que reciben daño.
/// </summary>
public interface IDamageable
{
    public void TakeDamage(int damage);
    public int CurrentHealth { get; }
    public int MaxHealth { get; }
    public bool IsDead { get; }
}