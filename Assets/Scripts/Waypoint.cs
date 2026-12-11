using UnityEngine;
using UnityEngine.AI;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private bool snapToNavMesh = true;
    [SerializeField] private LayerMask environmentLayer;

    private void Awake()
    {
        if (!snapToNavMesh)
            return;

        if (Physics.Raycast(transform.position, Vector3.down,
            out RaycastHit groundHit, 10f, environmentLayer))
        {
            if (NavMesh.SamplePosition(groundHit.point,
                out NavMeshHit navHit, 0.5f, NavMesh.AllAreas))
            {
                transform.position = navHit.position;
            }
        }
    }
}