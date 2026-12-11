using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerCamera))]
[RequireComponent(typeof(PlayerAudio))]
public class PlayerArchery : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    
    [Header("Gameplay Properties")]
    [SerializeField] private float minLaunchSpeed = 10f;
    [SerializeField] private float maxLaunchSpeed = 40f;
    [SerializeField] private float fullChargeTime = 0.5f;
    [SerializeField] private AnimationCurve chargeCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Header("Required References")]
    [SerializeField] private Animator fpAnimator;
    [SerializeField] private MeshRenderer fpArrowMeshRenderer;
    [SerializeField] private BowString bowString;
    [SerializeField] private ArrowPool arrowPool;
    [SerializeField] private Transform decorativeArrowTransform;
    [SerializeField] private PlayerBowPosition bowPosition;
    [Header("Shot Prediction")]
    [SerializeField] private LayerMask predictionMask;

    private float chargeTime;
    private float releaseSpeed;
    private bool inputLocked;
    private bool hideArrowWhenIdle;

    private PlayerCamera playerCamera;
    private PlayerAudio playerAudio;

    public enum ArcheryState
    {
        Unequipped,
        Equipping,
        Equipped,
        Drawing,
        Ready,
        Release,
        Unequipping
    }

    // Input actions.
    private InputAction fireAction;
    private InputAction equipAction;

    // Runtime gameplay varables.
    private ArcheryState state = ArcheryState.Unequipped;

    public ArcheryState State => state;

    public event Action<ArcheryState> OnStateChanged;

    private void Awake()
    {
        playerCamera = GetComponent<PlayerCamera>();
        playerAudio = GetComponent<PlayerAudio>();

        fireAction = inputActions.FindAction("Player/Fire");
        equipAction = inputActions.FindAction("Player/Equip");

        bowPosition.SetUnequippedPosition(true);

        fpArrowMeshRenderer.enabled = false;
    }

    private void OnEnable()
    {
        if (inputLocked) return;
        fireAction.Enable();
        equipAction.Enable();
    }

    private void OnDisable()
    {
        hideArrowWhenIdle = false;
        fpArrowMeshRenderer.enabled = false;
        fireAction.Disable();
        equipAction.Disable();
    }

    private void Update()
    {
        if (inputLocked) return;
        if (!playerCamera.IsFirstPerson)
        {
            if (equipAction.WasPressedThisFrame())
            {
                if (state == ArcheryState.Unequipped)
                    ChangeState(ArcheryState.Equipped);
                else if (state == ArcheryState.Equipped)
                    ChangeState(ArcheryState.Unequipped);
            }

            return;
        }

        switch (state)
        {
            case ArcheryState.Unequipped:
                if (equipAction.WasPressedThisFrame() || fireAction.WasPressedThisFrame())
                {
                    ChangeState(ArcheryState.Equipping);
                    
                    bowPosition.SetHeldPosition();
                }
                break;
            case ArcheryState.Equipping:
                if (bowPosition.TransitionIsComplete())
                {
                    ChangeState(ArcheryState.Equipped);
                }
                break;
            case ArcheryState.Equipped:
                if (fireAction.WasPressedThisFrame())
                {
                    hideArrowWhenIdle = false;
                    ChangeState(ArcheryState.Drawing);
                    
                    chargeTime = 0f;
                    bowPosition.SetAimPosition();
                    fpAnimator.SetTrigger("Draw");
                    fpArrowMeshRenderer.enabled = true;
                }
                else if (equipAction.WasPressedThisFrame())
                {
                    hideArrowWhenIdle = false;
                    fpArrowMeshRenderer.enabled = false;
                    ChangeState(ArcheryState.Unequipping);
                    
                    bowPosition.SetUnequippedPosition();
                }
                break;
            case ArcheryState.Drawing:
                break;
            case ArcheryState.Ready:
                if (equipAction.WasPressedThisFrame())
                {
                    CancelArchery(smoothVisuals: true);
                }
                else if (fireAction.IsPressed())
                {
                    chargeTime += Time.deltaTime;
                }
                else
                {
                    float chargeFactor = Mathf.Clamp01(chargeTime / fullChargeTime);

                    float power = Mathf.Clamp01(chargeCurve.Evaluate(chargeFactor));

                    releaseSpeed = Mathf.Lerp(
                        minLaunchSpeed,
                        maxLaunchSpeed,
                        power
                    );

                    fpAnimator.SetTrigger("Release");
                    ChangeState(ArcheryState.Release);
                }
                break;
            case ArcheryState.Release:
                break;
            case ArcheryState.Unequipping:
                if (bowPosition.TransitionIsComplete())
                {
                    ChangeState(ArcheryState.Unequipped);
                }
                break;
        }
    }

    private void LateUpdate()
    {
        if (hideArrowWhenIdle && state == ArcheryState.Equipped &&
            !fpAnimator.IsInTransition(0) &&
            fpAnimator.GetCurrentAnimatorStateInfo(0).IsName("ArcheryStandingIdle") &&
            bowPosition.TransitionIsComplete())
        {
            hideArrowWhenIdle = false;
            fpArrowMeshRenderer.enabled = false;
        }
    }

    private void ChangeState(ArcheryState newState)
    {
        if (state == newState)
            return;

        state = newState;
        OnStateChanged?.Invoke(state);
    }

    public void OnDrawComplete()
    {
        if (inputLocked || !playerCamera.IsFirstPerson || state != ArcheryState.Drawing)
            return;
        ChangeState(ArcheryState.Ready);
    }

    public void OnRecoilComplete()
    {
        if (inputLocked || !playerCamera.IsFirstPerson || state != ArcheryState.Release)
            return;

        ChangeState(ArcheryState.Equipped);
        bowPosition.SetHeldPosition();
    }

    public void OnBowStringAttach()
    {
        if (inputLocked || !playerCamera.IsFirstPerson || state != ArcheryState.Drawing)
            return;

        bowString.BeginDraw();
        playerAudio.PlayBowDraw();
    }

    public void OnBowStringRelease()
    {
        if (inputLocked || !playerCamera.IsFirstPerson || state != ArcheryState.Release) return;
        fpArrowMeshRenderer.enabled = false;
        bowString.Release();
        FireArrow();
    }

    public void LockGameplayInput()
    {
        inputLocked = true;
        CancelArchery();
        fireAction.Disable();
        equipAction.Disable();
    }

    private void FireArrow()
    {
        Vector3 spawnPosition = decorativeArrowTransform.position;
        Vector3 fireDirection = playerCamera.GetFireDirection(spawnPosition);

        bool predictedHeadshot = PredictHeadshot(
            spawnPosition,
            fireDirection.normalized * releaseSpeed
        );

        playerAudio.PlayBowRelease(predictedHeadshot);

        ArrowProjectile arrow = arrowPool.GetArrow(
            spawnPosition,
            Quaternion.LookRotation(fireDirection)
        );

        arrow.Launch(fireDirection, releaseSpeed, transform.position);
    }

    public void CancelArchery() => CancelArchery(smoothVisuals: false);

    private void CancelArchery(bool smoothVisuals)
    {
        bool wasEquipped = IsHoldingBow();
        if (playerAudio != null) playerAudio.StopBowDraw();

        fpAnimator.ResetTrigger("Draw");
        fpAnimator.ResetTrigger("Release");
        if (smoothVisuals)
            fpAnimator.CrossFadeInFixedTime("ArcheryStandingIdle", 0.25f, 0, 0f);
        else
            fpAnimator.Play("ArcheryStandingIdle", 0, 0f);

        chargeTime = 0f;
        releaseSpeed = 0f;

        hideArrowWhenIdle = smoothVisuals && wasEquipped;
        if (!hideArrowWhenIdle)
            fpArrowMeshRenderer.enabled = false;
        bowString.Release();

        if (wasEquipped)
        {
            ChangeState(ArcheryState.Equipped);
            bowPosition.SetHeldPosition(!smoothVisuals);
        }
        else
        {
            ChangeState(ArcheryState.Unequipped);
            bowPosition.SetUnequippedPosition(true);
        }
    }

    public bool IsFiring()
    {
        return state == ArcheryState.Drawing ||
               state == ArcheryState.Ready ||
               state == ArcheryState.Release;
    }

    public bool IsHoldingBow()
    {
        return state == ArcheryState.Equipping ||
               state == ArcheryState.Equipped ||
               IsFiring();
    }

    public void SyncFirstPersonBow()
    {
        if (IsHoldingBow())
            bowPosition.SetHeldPosition(true);
        else
            bowPosition.SetUnequippedPosition(true);
    }

    private bool PredictHeadshot(Vector3 position, Vector3 velocity)
    {
        const float timeStep = 0.025f;
        const float maxTime = 3f;

        Vector3 previousPosition = position;

        for (float t = timeStep; t <= maxTime; t += timeStep)
        {
            Vector3 nextPosition =
                position +
                velocity * t +
                0.5f * Physics.gravity * t * t;

            if (Physics.Linecast(
                previousPosition,
                nextPosition,
                out RaycastHit hit,
                predictionMask,
                QueryTriggerInteraction.Ignore))
            {
                Health health = hit.collider.GetComponentInParent<Health>();

                return hit.collider.CompareTag("Headshot") &&
                       health != null &&
                       !health.IsDead;
            }

            previousPosition = nextPosition;
        }

        return false;
    }
}
