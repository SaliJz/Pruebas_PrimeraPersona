using UnityEngine;

public class CameraTargetFollow : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private Transform targetToFollow;
    [SerializeField] private float heightOffset = 1.5f;
    [SerializeField] private bool debugGizmos = true;

    private void LateUpdate()
    {
        if (targetToFollow == null) return;

        Vector3 targetPos = targetToFollow.position;
        targetPos.y += heightOffset;
        transform.position = targetPos;

        transform.rotation = Quaternion.identity;
    }

    private void OnDrawGizmos()
    {
        if (!debugGizmos) return;

        if (targetToFollow == null) return;
        Gizmos.color = Color.cyan;
        Vector3 targetPos = targetToFollow.position;
        targetPos.y += heightOffset;
        Gizmos.DrawLine(transform.position, targetPos);
        Gizmos.DrawSphere(targetPos, 0.1f);
    }
}