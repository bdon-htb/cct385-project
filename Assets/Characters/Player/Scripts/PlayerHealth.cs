using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(PlayerAnimation))]
public class PlayerHealth : MonoBehaviour
{
    private Health health;
    private PlayerAnimation playerAnimation;

    private void Awake()
    {
        health = GetComponent<Health>();
        playerAnimation = GetComponent<PlayerAnimation>();
    }

    private void OnEnable()
    {
        health.OnDamageTaken += HandleDamageTaken;
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDamageTaken -= HandleDamageTaken;
        health.OnDeath -= HandleDeath;
    }

    private void HandleDamageTaken()
    {
        playerAnimation.PlayHitReaction();
    }

    private void HandleDeath()
    {
        Debug.Log("Player died.");
    }
}