using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New_AI_Configuration", menuName = "AI/AI Configuration")]
public class AI_Configuration : ScriptableObject
{
    [Header("Sensory Systems")]
    public float sightRange = 20f;
    public float sightAngle = 90f;
    public float hearingRange = 75f;
    public float memoryDuration = 10f; // Cuánto tiempo recuerda un estímulo

    [Header("Movement")]
    public float patrolSpeed = 2.5f;
    public float huntSpeed = 6f;
    public float acceleration = 8f;

    [Header("Combat")]
    public float attackRange = 2.5f;
    public float attackCooldown = 1.5f;
    public int attackDamage = 25;

    [Header("Behavior")]
    public float investigationDuration = 5f; // Cuánto tiempo investiga un punto antes de aburrirse
    [Tooltip("El nivel de intensidad de un estímulo necesario para pasar del estado de patrulla a la caza.")]
    public float huntThreshold = 50f;
}
