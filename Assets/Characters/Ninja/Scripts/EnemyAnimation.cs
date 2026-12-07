using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(Animator))]
public class EnemyAnimation : MonoBehaviour
{
    private EnemyMovement enemyMovement;
    private Animator animator;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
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
}
