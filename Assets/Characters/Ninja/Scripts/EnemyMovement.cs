using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 1.5f;
    [SerializeField] private float runSpeed = 4f;

    private NavMeshAgent agent;

    public float Speed => agent.velocity.magnitude;

    public bool HasArrived =>
        !agent.pathPending &&
        agent.pathStatus == NavMeshPathStatus.PathComplete &&
        agent.remainingDistance <= agent.stoppingDistance;

    public bool IsMoving => agent.velocity.sqrMagnitude > 0.01f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void WalkTo(Vector3 destination)
    {
        MoveTo(destination, walkSpeed);
    }

    public void RunTo(Vector3 destination)
    {
        MoveTo(destination, runSpeed);
    }

    private void MoveTo(Vector3 destination, float speed)
    {
        agent.speed = speed;
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Stop()
    {
        agent.isStopped = true;
    }
}