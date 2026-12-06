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
        float moveSpeed = enemyMovement.IsMoving ? 0.5f : 0;

        animator.SetFloat(
            "MoveSpeed",
            moveSpeed,
            0.15f,
            Time.deltaTime
        );
    }
}
