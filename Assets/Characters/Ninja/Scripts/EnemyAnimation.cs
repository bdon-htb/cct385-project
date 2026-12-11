using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyAudio))]
[RequireComponent(typeof(Animator))]
public class EnemyAnimation : MonoBehaviour
{
    private EnemyMovement enemyMovement;
    private EnemyAudio enemyAudio;
    private Animator animator;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        enemyAudio = GetComponent<EnemyAudio>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        float moveSpeed = 0f;
        
        if (enemyMovement.IsSprinting)
            moveSpeed = 1;
        else if (enemyMovement.IsMoving)
            moveSpeed = 0.5f;

        animator.SetFloat(
            "MoveSpeed",
            moveSpeed,
            0.15f,
            Time.deltaTime
        );
    }

    public void StartLookAround()
    {
        animator.SetBool("IsLookingAround", true);
    }

    public void StopLookAround()
    {
        animator.SetBool("IsLookingAround", false);
    }

    public void PlayHitReaction()
    {
        animator.ResetTrigger("Attack1");
        animator.ResetTrigger("Attack2");
        animator.ResetTrigger("Attack3");

        animator.SetTrigger("HitReaction");
    }

    public void SetFightingStance(bool active)
    {
        animator.SetBool("IsAttacking", active);
    }

    public void PlayAttack()
    {
        int attack = Random.Range(1, 4);
        animator.SetTrigger($"Attack{attack}");
    }

    public void StartJump()
    {
        animator.SetTrigger("Jump");
    }

    public void SetAirborne(bool airborne)
    {
        animator.SetBool("IsAirborne", airborne);
    }

    public void Land()
    {
        SetAirborne(false);
    }

    public void OnFootstep()
    {
        enemyAudio.PlayFootstep();
    }
}
