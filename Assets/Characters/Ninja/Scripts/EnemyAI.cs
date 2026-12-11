using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyAnimation))]
[RequireComponent(typeof(Perception))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Ragdoll))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyCombat))]
public class EnemyAI : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waypointWaitTime = 2f;

    [Header("Chase")]
    [SerializeField] private float loseSightTime = 0.75f;

    [Header("Investigate")]
    [SerializeField] private float investigationDuration = 5f;
    [SerializeField, Min(0f)]
    private float damageInvestigationDistance = 10f;

    [Header("Field of View")]
    [SerializeField] private float patrolFieldOfView = 90f;
    [SerializeField] private float chaseFieldOfView = 180f;
    [SerializeField] private float investigationTravelFieldOfView = 120f;
    [SerializeField] private float investigationFieldOfView = 45f;

    [Header("Combat")]
    [SerializeField] private float staggerDuration = 0.5f;

    [Header("Alert")]
    [SerializeField, Min(0f)] private float alertRadius = 10f;

    public enum EnemyState
    {
        Patrol,
        Investigate,
        Chase,
        Attack,
        Dead
    }

    private EnemyMovement enemyMovement;
    private EnemyAnimation enemyAnimation;
    private Perception enemyPerception;
    private EnemyCombat enemyCombat;
    private Health health;
    private Ragdoll ragdoll;
    private CapsuleCollider rootCollider;
    private Rigidbody rootRigidBody;
    private NavMeshAgent agent;

    private Transform player;
    private Health playerHealth;
    private EnemyState state = EnemyState.Patrol;

    // Patrol
    private int currentWaypointIndex;
    private float waitTimer;

    // Chase
    private float loseSightTimer;
    private Vector3 lastKnownPlayerPosition;

    // Investigate
    private Vector3 investigationPosition;
    private float investigationTimer;
    // Combat
    private float staggerTimer;

    private bool pendingHitReaction;
    private Vector3 pendingDamageDirection;

    private static event Action<Vector3, Vector3, float> OnAlert;
    public static event Action<EnemyAI, bool> OnDirectSightChanged;
    private bool canDirectlySeePlayer;

    public EnemyState State => state;
    public bool CanDirectlySeePlayer => canDirectlySeePlayer;
    public bool IsSuspended { get; private set; }

    public void SuspendForVictory()
    {
        if (IsSuspended || state == EnemyState.Dead) return;
        IsSuspended = true;
        ReportDirectSight(false);
        enemyCombat.CancelAttack();
        enemyAnimation.SetFightingStance(false);
        enemyAnimation.StopLookAround();
        enemyMovement.StopAfterCurrentLink();
    }

    private Transform CurrentWaypoint =>
        waypoints != null &&
        currentWaypointIndex >= 0 &&
        currentWaypointIndex < waypoints.Length
            ? waypoints[currentWaypointIndex]
            : null;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        enemyAnimation = GetComponent<EnemyAnimation>();
        enemyPerception = GetComponent<Perception>();
        enemyCombat = GetComponent<EnemyCombat>();
        health = GetComponent<Health>();
        ragdoll = GetComponent<Ragdoll>();
        rootCollider = GetComponent<CapsuleCollider>();
        rootRigidBody = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
            playerHealth = player.GetComponent<Health>();

        SetPerception(patrolFieldOfView, false);
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
        health.OnDamageTaken += HandleDamageTaken;

        enemyPerception.OnNoiseHeard += HandleNoiseHeard;

        OnAlert += HandleAlert;
    }

    private void OnDisable()
    {
        ReportDirectSight(false);
        health.OnDeath -= HandleDeath;
        health.OnDamageTaken -= HandleDamageTaken;

        enemyPerception.OnNoiseHeard -= HandleNoiseHeard;

        OnAlert -= HandleAlert;
    }

    private void Start()
    {
        MoveToCurrentWaypoint();
    }

    private void Update()
    {
        if (IsSuspended) return;
        if (state == EnemyState.Dead)
            return;

        if (enemyMovement.IsJumping)
            return;

        if (pendingHitReaction)
        {
            pendingHitReaction = false;
            HandleDamageTaken(pendingDamageDirection);
            return;
        }

        if (playerHealth != null && playerHealth.IsDead)
        {
            ReportDirectSight(false);
            if (state != EnemyState.Patrol)
                ChangeState(EnemyState.Patrol);

            return;
        }

        if (staggerTimer > 0f)
        {
            staggerTimer -= Time.deltaTime;

            if (staggerTimer <= 0f)
                ResumeBehaviour();

            return;
        }

        switch (state)
        {
            case EnemyState.Patrol:
                HandlePatrol();
                break;

            case EnemyState.Investigate:
                HandleInvestigate();
                break;

            case EnemyState.Chase:
                HandleChase();
                break;

            case EnemyState.Attack:
                HandleAttack();
                break;
        }
    }

    private void ResumeBehaviour()
    {
        switch (state)
        {
            case EnemyState.Patrol:
                MoveToCurrentWaypoint();
                break;

            case EnemyState.Chase:
                enemyMovement.RunTo(lastKnownPlayerPosition);
                break;

            case EnemyState.Investigate:
                if (investigationTimer == 0f)
                    enemyMovement.WalkTo(investigationPosition);
                else
                    enemyAnimation.StartLookAround();

                break;

            case EnemyState.Attack:
                ChangeState(EnemyState.Chase);
                break;
        }
    }

    private void ChangeState(EnemyState newState)
    {
        if (state == newState)
            return;

        // Exit current state.
        switch (state)
        {
            case EnemyState.Patrol:
                waitTimer = 0f;
                break;

            case EnemyState.Chase:
                loseSightTimer = 0f;
                break;

            case EnemyState.Investigate:
                investigationTimer = 0f;

                enemyAnimation.StopLookAround();

                break;

            case EnemyState.Attack:
                enemyCombat.CancelAttack();
                enemyAnimation.SetFightingStance(false);
                break;
        }

        state = newState;

        // Enter new state.
        switch (state)
        {
            case EnemyState.Patrol:
                SetPerception(patrolFieldOfView, false);
                MoveToCurrentWaypoint();
                break;

            case EnemyState.Chase:
                SetPerception(chaseFieldOfView, false);
                enemyMovement.RunTo(lastKnownPlayerPosition);
                break;

            case EnemyState.Investigate:
                SetPerception(investigationTravelFieldOfView, false);
                enemyMovement.WalkTo(investigationPosition);
                break;

            case EnemyState.Attack:
                SetPerception(chaseFieldOfView, false);
                enemyMovement.Stop();
                enemyAnimation.SetFightingStance(true);
                break;

            case EnemyState.Dead:
                SetPerception(patrolFieldOfView, false);
                enemyMovement.CancelJump();
                enemyMovement.Stop();
                enemyAnimation.enabled = false;

                agent.enabled = false;
                rootCollider.enabled = false;

                rootRigidBody.isKinematic = true;
                rootRigidBody.useGravity = false;
                rootRigidBody.detectCollisions = false;

                ragdoll.SetActive(true);
                break;
        }
    }

    private void HandlePatrol()
    {
        if (CheckPlayerSight())
        {
            EnterChase();
            return;
        }

        if (CurrentWaypoint == null || !enemyMovement.HasArrived)
            return;

        waitTimer += Time.deltaTime;

        if (waitTimer < waypointWaitTime)
            return;

        waitTimer = 0f;

        AdvanceWaypoint();
        MoveToCurrentWaypoint();
    }

    private void EnterChase()
    {
        if (state == EnemyState.Chase)
            return;

        lastKnownPlayerPosition = player.position;

        ChangeState(EnemyState.Chase);

        OnAlert?.Invoke(
            transform.position,
            lastKnownPlayerPosition,
            alertRadius
        );
    }

    private void HandleChase()
    {
        if (CheckPlayerSight())
        {
            loseSightTimer = 0f;
            lastKnownPlayerPosition = player.position;

            if (enemyCombat.IsInRange(player))
            {
                ChangeState(EnemyState.Attack);
                return;
            }

            enemyMovement.RunTo(lastKnownPlayerPosition);
        }
        else
        {
            loseSightTimer += Time.deltaTime;

            if (loseSightTimer >= loseSightTime)
            {
                EnterInvestigate(lastKnownPlayerPosition);
            }
        }
    }

    private void EnterInvestigate(Vector3 position)
    {
        investigationPosition = position;

        // Allow an existing investigation to be redirected.
        if (state == EnemyState.Investigate)
        {
            investigationTimer = 0f;
            enemyAnimation.StopLookAround();
            SetPerception(investigationTravelFieldOfView, false);
            enemyMovement.WalkTo(investigationPosition);
            return;
        }

        ChangeState(EnemyState.Investigate);
    }

    private void HandleInvestigate()
    {
        if (CheckPlayerSight())
        {
            EnterChase();
            return;
        }

        if (!enemyMovement.HasReachedPathEnd)
            return;

        // Begin searching upon arrival.
        if (investigationTimer == 0f)
        {
            enemyMovement.Stop();
            enemyAnimation.StartLookAround();

            SetPerception(investigationFieldOfView, true);
        }

        investigationTimer += Time.deltaTime;

        if (investigationTimer >= investigationDuration)
        {
            ChangeState(EnemyState.Patrol);
        }
    }

    private void SetPerception(float fieldOfView, bool useEyeDirection)
    {
        enemyPerception.FieldOfView = fieldOfView;
        enemyPerception.UseEyeDirection = useEyeDirection;
    }

    private void MoveToCurrentWaypoint()
    {
        if (CurrentWaypoint != null)
            enemyMovement.WalkTo(CurrentWaypoint.position);
        else
            enemyMovement.Stop();
    }

    private void HandleDeath()
    {
        ReportDirectSight(false);
        ChangeState(EnemyState.Dead);
    }

    private bool CheckPlayerSight()
    {
        bool visible = enemyPerception.CanSee(player);
        ReportDirectSight(visible);
        return visible;
    }

    private void ReportDirectSight(bool visible)
    {
        if (canDirectlySeePlayer == visible) return;
        canDirectlySeePlayer = visible;
        OnDirectSightChanged?.Invoke(this, visible);
    }

    private void AdvanceWaypoint()
    {
        currentWaypointIndex =
            (currentWaypointIndex + 1) % waypoints.Length;
    }

    private void HandleDamageTaken(Vector3 direction)
    {
        if (IsSuspended) return;
        if (enemyMovement.IsJumping)
        {
            pendingHitReaction = true;
            pendingDamageDirection = direction;
            return;
        }

        if (state == EnemyState.Patrol ||
            state == EnemyState.Investigate)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                Vector3 sourceDirection = -direction.normalized;

                Vector3 investigationTarget =
                    transform.position +
                    sourceDirection * damageInvestigationDistance;

                if (NavMesh.SamplePosition(
                    investigationTarget,
                    out NavMeshHit hit,
                    3f,
                    NavMesh.AllAreas))
                {
                    investigationTarget = hit.position;
                }

                EnterInvestigate(investigationTarget);
            }
        }

        staggerTimer = staggerDuration;

        enemyMovement.Stop();
        enemyCombat.CancelAttack();
        enemyAnimation.PlayHitReaction();
    }

    private void HandleAttack()
    {
        bool canSeePlayer = CheckPlayerSight();
        if (canSeePlayer)
            lastKnownPlayerPosition = player.position;

        if (enemyCombat.IsAttacking)
            return;

        if (!enemyCombat.IsInRange(player) || !canSeePlayer)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.LookRotation(direction),
                720f * Time.deltaTime
            );
        }

        if (enemyCombat.CanAttack &&
            enemyCombat.IsFacingTarget(player))
        {
            enemyCombat.Attack(player);
        }
    }

    private void HandleNoiseHeard(Vector3 position)
    {
        if (IsSuspended) return;
        if (enemyMovement.IsJumping || staggerTimer > 0f)
            return;

        switch (state)
        {
            case EnemyState.Patrol:
            case EnemyState.Investigate:
                EnterInvestigate(position);
                break;
        }
    }

    private void HandleAlert(
        Vector3 origin,
        Vector3 targetPosition,
        float radius)
    {
        if (IsSuspended) return;
        if (state == EnemyState.Dead ||
            state == EnemyState.Chase ||
            state == EnemyState.Attack ||
            enemyMovement.IsJumping)
            return;

        if ((origin - transform.position).sqrMagnitude >
            radius * radius)
            return;

        lastKnownPlayerPosition = targetPosition;

        ChangeState(EnemyState.Chase);

        if (staggerTimer > 0f)
            enemyMovement.Stop();
    }
}
