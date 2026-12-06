using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waypointWaitTime = 2f;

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
    private EnemyState state = EnemyState.Patrol;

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
                Patrol();
                break;
        }
    }

    private void Patrol()
    {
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

    private void MoveToCurrentWaypoint()
    {
        if (CurrentWaypoint != null)
            enemyMovement.WalkTo(CurrentWaypoint.position);
    }

    private void AdvanceWaypoint()
    {
        currentWaypointIndex =
            (currentWaypointIndex + 1) % waypoints.Length;
    }
}