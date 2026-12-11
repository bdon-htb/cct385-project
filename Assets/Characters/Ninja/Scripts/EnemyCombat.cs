using UnityEngine;

[RequireComponent(typeof(EnemyAnimation))]
public class EnemyCombat : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 1;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float attackAngle = 60f;

    private EnemyAnimation enemyAnimation;
    private Transform target;
    private float cooldownTimer;
    private bool hasDealtDamage;

    public bool IsAttacking { get; private set; }

    public bool CanAttack =>
        !IsAttacking && cooldownTimer <= 0f;

    private void Awake()
    {
        enemyAnimation = GetComponent<EnemyAnimation>();
    }

    private void Update()
    {
        cooldownTimer = Mathf.Max(
            0f, cooldownTimer - Time.deltaTime
        );
    }

    public bool IsInRange(Transform target)
    {
        return target != null &&
            (target.position - transform.position).sqrMagnitude
            <= attackRange * attackRange;
    }

    public bool IsFacingTarget(Transform target)
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        return Vector3.Angle(transform.forward, direction)
            <= attackAngle * 0.5f;
    }

    public void Attack(Transform target)
    {
        if (!CanAttack || !IsInRange(target))
            return;

        this.target = target;
        IsAttacking = true;
        hasDealtDamage = false;

        enemyAnimation.PlayAttack();
    }

    // Animation event.
    public void OnAttackHit()
    {
        if (!IsAttacking || hasDealtDamage)
            return;

        hasDealtDamage = true;

        if (!IsInRange(target) || !IsFacingTarget(target))
            return;

        if (target.TryGetComponent(out Health health))
        {
            health.TakeDamage(damage);
        }
    }

    // Animation event.
    public void OnAttackComplete()
    {
        if (!IsAttacking)
            return;

        IsAttacking = false;
        cooldownTimer = attackCooldown;
        target = null;
    }

    public void CancelAttack()
    {
        IsAttacking = false;
        cooldownTimer = attackCooldown;
        target = null;
    }
}