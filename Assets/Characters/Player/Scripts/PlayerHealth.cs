using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Ragdoll))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerArchery))]
[RequireComponent(typeof(PlayerAnimation))]
[RequireComponent(typeof(PlayerCamera))]
[RequireComponent(typeof(CharacterController))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private GameObject droppedBowPrefab;
    [SerializeField] private Transform bowDropAnchor;

    private Health health;
    private Ragdoll ragdoll;
    private PlayerMovement playerMovement;
    private PlayerArchery playerArchery;
    private PlayerAnimation playerAnimation;
    private PlayerCamera playerCamera;
    private CharacterController characterController;

    private bool hasDroppedBow;

    private void Awake()
    {
        health = GetComponent<Health>();
        ragdoll = GetComponent<Ragdoll>();
        playerMovement = GetComponent<PlayerMovement>();
        playerArchery = GetComponent<PlayerArchery>();
        playerAnimation = GetComponent<PlayerAnimation>();
        playerCamera = GetComponent<PlayerCamera>();
        characterController = GetComponent<CharacterController>();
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

    private void HandleDamageTaken(Vector3 direction)
    {
        playerAnimation.PlayHitReaction();
    }

    private void HandleDeath()
    {
        playerCamera.ForceThirdPerson();

        playerMovement.enabled = false;
        playerArchery.enabled = false;

        playerAnimation.PlayDeath();
    }

    public void ActivateRagdoll()
    {
        if (!health.IsDead || ragdoll.IsActive)
            return;

        playerAnimation.enabled = false;
        characterController.enabled = false;

        ragdoll.SetActive(true);
    }

    // Animation event.
    public void DropBow()
    {
        if (!health.IsDead || hasDroppedBow ||
            !playerArchery.IsHoldingBow())
            return;

        hasDroppedBow = true;

        Instantiate(
            droppedBowPrefab,
            bowDropAnchor.position,
            bowDropAnchor.rotation
        );

        playerCamera.HideBow();
    }
}