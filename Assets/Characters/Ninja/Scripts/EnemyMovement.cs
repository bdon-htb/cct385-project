using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 1.5f;
    [SerializeField] private float runSpeed = 4f;

    [Header("Jump Traversal")]
    [SerializeField, Min(0f)] private float jumpHeight = 1.5f;
    [SerializeField, Min(0.01f)] private float jumpDuration = 0.9f;

    private NavMeshAgent agent;
    private EnemyAnimation enemyAnimation;

    private bool hasLaunchedJump;
    private Vector3 jumpStart;
    private Vector3 jumpEnd;
    private float jumpElapsed;
    private bool stopAfterLink;

    public bool IsJumping { get; private set; }

    public float Speed => agent.velocity.magnitude;

    public bool HasArrived =>
        !IsJumping &&
        !agent.pathPending &&
        agent.pathStatus == NavMeshPathStatus.PathComplete &&
        agent.remainingDistance <= agent.stoppingDistance;

    public bool HasReachedPathEnd =>
        !IsJumping &&
        !agent.pathPending &&
        (!agent.hasPath ||
         agent.remainingDistance <= agent.stoppingDistance);

    public bool IsMoving =>
        agent.velocity.sqrMagnitude > 0.01f;

    public bool IsSprinting =>
        IsMoving && agent.speed == runSpeed;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimation = GetComponent<EnemyAnimation>();

        agent.updateRotation = true;
        agent.autoTraverseOffMeshLink = false;
    }

    private void Update()
    {
        if (!agent.enabled)
            return;

        if (IsJumping)
        {
            UpdateJump();
            return;
        }

        if (agent.isOnNavMesh && agent.isOnOffMeshLink)
            PrepareJump();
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
        if (IsJumping)
            return;

        agent.speed = speed;
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Stop()
    {
        agent.isStopped = true;
    }

    public void StopAfterCurrentLink()
    {
        stopAfterLink = true;
        if (!agent.enabled || !agent.isOnNavMesh || IsJumping || agent.isOnOffMeshLink)
            return;
        agent.isStopped = true;
    }

    private void PrepareJump()
    {
        IsJumping = true;
        hasLaunchedJump = false;
        jumpElapsed = 0f;

        OffMeshLinkData link = agent.currentOffMeshLinkData;

        jumpStart = transform.position;
        jumpEnd = link.endPos + Vector3.up * agent.baseOffset;

        agent.updatePosition = false;
        agent.updateRotation = false;

        Vector3 direction = jumpEnd - jumpStart;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);

        enemyAnimation.StartJump();
    }

    // Animation event receiver.
    public void LaunchJump()
    {
        if (!IsJumping || hasLaunchedJump || !agent.enabled)
            return;

        hasLaunchedJump = true;
        enemyAnimation.SetAirborne(true);
    }

    private void UpdateJump()
    {
        if (!hasLaunchedJump)
            return;

        jumpElapsed += Time.deltaTime;

        float t = Mathf.Clamp01(jumpElapsed / jumpDuration);

        Vector3 position = Vector3.Lerp(jumpStart, jumpEnd, t);
        position.y += 4f * jumpHeight * t * (1f - t);

        transform.position = position;

        if (t >= 1f)
            CompleteJump();
    }

    private void CompleteJump()
    {
        transform.position = jumpEnd;

        agent.CompleteOffMeshLink();

        agent.updatePosition = true;
        agent.updateRotation = true;

        enemyAnimation.Land();

        IsJumping = false;
        hasLaunchedJump = false;
        if (stopAfterLink && agent.enabled && agent.isOnNavMesh)
            agent.isStopped = true;
    }

    public void CancelJump()
    {
        if (!IsJumping)
            return;

        IsJumping = false;
        hasLaunchedJump = false;
        jumpElapsed = 0f;

        enemyAnimation.Land();
    }
}
