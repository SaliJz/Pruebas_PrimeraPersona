using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AI_MovementController : MonoBehaviour
{
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void MoveTo(Vector3 destination)
    {
        if (agent != null)
        {
            agent.SetDestination(destination);
        }
    }

    public void Stop()
    {
        if (agent != null && agent.hasPath)
        {
            agent.ResetPath();
        }
    }

    public void SetMovementProfile(float speed, float acceleration)
    {
        if (agent != null)
        {
            agent.speed = speed;
            agent.acceleration = acceleration;
            agent.isStopped = false; // Asegurarse de que puede moverse
        }
    }
}