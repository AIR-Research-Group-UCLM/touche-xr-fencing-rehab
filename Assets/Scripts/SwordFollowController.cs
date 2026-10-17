using UnityEngine;

public class SwordFollowController : MonoBehaviour
{
    public Transform target;
    public float followSpeed = 50f;
    public float rotationSpeed = 50f;

    [Header("Grip offset")]
    public Vector3 positionOffset = Vector3.zero;
    public Vector3 rotationOffset = Vector3.zero;

    [Header("Repulsion (parry)")]
    [Tooltip("How long (seconds) the follow 'yields' after a repulsion")]
    [Range(0f, 1f)] public float repulsionYieldTime = 0.25f;

    [Tooltip("How much the follow is weakened during the repulsion (0 = follow off, 1 = normal)")]
    [Range(0f, 1f)] public float repulsionFollowFactor = 0.1f;

    private Rigidbody rb;
    private float repulsionEndTime = -999f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (target == null) return;

        // Compute desired position and rotation with offset
        Vector3 targetPosition = target.position + target.TransformDirection(positionOffset);
        Quaternion targetRotation = target.rotation * Quaternion.Euler(rotationOffset);

        // During the repulsion, we reduce the strength of the follow
        float currentFollowFactor = 1f;
        if (Time.time < repulsionEndTime)
        {
            currentFollowFactor = repulsionFollowFactor;
        }

        // Move with physics (modulated by the repulsion factor)
        Vector3 positionDelta = targetPosition - transform.position;
        rb.linearVelocity = positionDelta * followSpeed * currentFollowFactor
                            + rb.linearVelocity * (1f - currentFollowFactor);

        // Rotate with physics
        Quaternion rotationDelta = targetRotation * Quaternion.Inverse(transform.rotation);
        rotationDelta.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f) angle -= 360f;
        if (Mathf.Abs(angle) > 0.01f)
        {
            Vector3 angularTarget = axis.normalized * angle * Mathf.Deg2Rad * rotationSpeed;
            rb.angularVelocity = angularTarget * currentFollowFactor;
        }
    }

    public void TriggerRepulsionYield()
    {
        repulsionEndTime = Time.time + repulsionYieldTime;
    }
}
