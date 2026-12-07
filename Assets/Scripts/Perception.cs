using UnityEngine;

public class Perception : MonoBehaviour
{
    [SerializeField] private Transform eyes;
    [SerializeField] private float viewDistance = 15f;
    [SerializeField] private float fieldOfView = 90f;
    [SerializeField] private LayerMask obstructionMask;

    private void OnDrawGizmosSelected()
    {
        if (eyes == null)
            return;

        Gizmos.color = Color.green;
        DrawVisionCone(eyes.position, transform.forward);
    }

    private void DrawVisionCone(Vector3 origin, Vector3 direction)
    {
        const int segments = 32;

        float halfAngle = fieldOfView * 0.5f * Mathf.Deg2Rad;
        float radius = Mathf.Sin(halfAngle) * viewDistance;
        float length = Mathf.Cos(halfAngle) * viewDistance;

        Quaternion rotation = Quaternion.LookRotation(direction);
        Vector3 center = origin + direction * length;

        for (int i = 0; i < segments; i++)
        {
            float a = 2f * Mathf.PI * i / segments;
            float b = 2f * Mathf.PI * (i + 1) / segments;

            Vector3 p1 = center + rotation * new Vector3(
                Mathf.Cos(a) * radius,
                Mathf.Sin(a) * radius,
                0f
            );

            Vector3 p2 = center + rotation * new Vector3(
                Mathf.Cos(b) * radius,
                Mathf.Sin(b) * radius,
                0f
            );

            Gizmos.DrawLine(p1, p2);

            if (i % 8 == 0)
                Gizmos.DrawLine(origin, p1);
        }
    }

    public bool CanSee(Transform target)
    {
        if (target == null || eyes == null)
            return false;

        // Character roots are often at their feet; aim at the body instead.
        Collider targetCollider = target.GetComponent<Collider>();
        Vector3 targetPoint = targetCollider != null
            ? targetCollider.bounds.center
            : target.position;
        Vector3 direction = targetPoint - eyes.position;

        if (direction.sqrMagnitude > viewDistance * viewDistance)
            return false;

        if (Vector3.Angle(transform.forward, direction) > fieldOfView * 0.5f)
            return false;

        return !Physics.Linecast(
            eyes.position,
            targetPoint,
            obstructionMask,
            QueryTriggerInteraction.Ignore
        );
    }
}
