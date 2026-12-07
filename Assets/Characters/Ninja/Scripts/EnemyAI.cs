using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(Perception))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waypointWaitTime = 2f;
    [SerializeField] private float loseSightTime = 3f;

    public enum EnemyState
    {
        Patrol,
        Alert,
        Investigate,
        Chase,
        Attack,
        Dead
    }

    private int currentWaypointIndex;
    private float waitTimer;

    private EnemyMovement enemyMovement;
    private Perception enemyPerception;

    private Transform player;
    private EnemyState state = EnemyState.Patrol;
    private float loseSightTimer;
    private Vector3 lastKnownPlayerPosition;

    public EnemyState State => state;

    private Transform CurrentWaypoint =>
        waypoints != null &&
        currentWaypointIndex >= 0 &&
        currentWaypointIndex < waypoints.Length
            ? waypoints[currentWaypointIndex]
            : null;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        enemyPerception = GetComponent<Perception>();

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    private void Start()
    {
        MoveToCurrentWaypoint();
    }

    private void Update()
    {
        switch (state)
        {
            case EnemyState.Patrol:
                HandlePatrol();
                break;
            case EnemyState.Chase:
                HandleChase();
                break;
        }
    }

    private void HandlePatrol()
    {
        if (enemyPerception.CanSee(player))
        {
            waitTimer = 0f;
            loseSightTimer = 0f;
            lastKnownPlayerPosition = player.position;
            state = EnemyState.Chase;
            enemyMovement.RunTo(lastKnownPlayerPosition);
            return;
        }

        if (CurrentWaypoint == null)
            return;

        if (!enemyMovement.HasArrived)
            return;

        waitTimer += Time.deltaTime;

        if (waitTimer < waypointWaitTime)
            return;

        waitTimer = 0f;
        AdvanceWaypoint();
        MoveToCurrentWaypoint();
    }

    private void HandleChase()
    {
        if (enemyPerception.CanSee(player))
        {
            loseSightTimer = 0f;
            lastKnownPlayerPosition = player.position;
            enemyMovement.RunTo(lastKnownPlayerPosition);
        }
        else
        {
            loseSightTimer += Time.deltaTime;

            if (loseSightTimer >= loseSightTime && enemyMovement.HasReachedPathEnd)
            {
                loseSightTimer = 0f;
                waitTimer = 0f;
                state = EnemyState.Patrol;
                MoveToCurrentWaypoint();
                return;
            }
        }
    }

    private void MoveToCurrentWaypoint()
    {
        if (CurrentWaypoint != null)
            enemyMovement.WalkTo(CurrentWaypoint.position);
        else
            enemyMovement.Stop();
    }

    private void AdvanceWaypoint()
    {
        currentWaypointIndex =
            (currentWaypointIndex + 1) % waypoints.Length;
    }
}
