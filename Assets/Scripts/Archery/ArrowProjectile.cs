using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ArrowProjectile : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 1;
    [SerializeField] private float embedDepth = 0.15f;
    [SerializeField] private SoundEffect[] impactSFX;
    [SerializeField] private GameObject impactEffectPrefab;
    [SerializeField, Min(0f)] private float deathImpulse = 5f;
    [SerializeField, Min(0f)] private float impactNoiseRadius = 8f;
    [SerializeField, Min(1)] private int headshotMultiplier = 2;

    [Header("Flight Noise")]
    [SerializeField, Min(0f)] private float flightNoiseRadius = 2f;
    [SerializeField, Min(0.01f)] private float flightNoiseInterval = 0.05f;

    [Header("Required References")]
    [SerializeField] private Transform arrowTip;
    [SerializeField] private TrailRenderer arrowTrail;
    [SerializeField] private AudioSource audioSource;

    private Rigidbody rigidBody;
    private bool isEmbedded;
    private Vector3 firedFrom;
    private float flightNoiseTimer;
    public static event System.Action<Health, bool> OnEnemyKilled;

    private void Awake()
    {
        Initialize();

        foreach (SoundEffect sfx in impactSFX)
        {
            sfx.Initialize(audioSource);
        }
    }

    private void Initialize()
    {
        if (rigidBody == null)
            rigidBody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (isEmbedded)
            return;

        if (rigidBody.linearVelocity.sqrMagnitude > 0.01f)
        {
            rigidBody.MoveRotation(
                Quaternion.LookRotation(rigidBody.linearVelocity));

            flightNoiseTimer += Time.fixedDeltaTime;

            if (flightNoiseTimer >= flightNoiseInterval)
            {
                flightNoiseTimer = 0f;
                NoiseSystem.Emit(transform.position, flightNoiseRadius);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isEmbedded)
            return;
    
        isEmbedded = true;

        arrowTrail.emitting = false;

        ContactPoint contact = collision.GetContact(0);

        NoiseSystem.Emit(contact.point, impactNoiseRadius);

        Health health = collision.collider.GetComponentInParent<Health>();

        if (health != null && !health.IsDead)
        {
            Vector3 impactDirection = rigidBody.linearVelocity.normalized;

            bool isHeadshot = collision.collider.CompareTag("Headshot");

            int finalDamage = isHeadshot
                ? damage * headshotMultiplier
                : damage;

            health.TakeDamage(finalDamage, impactDirection);

            if (health.IsDead)
            {
                if (health.TryGetComponent<EnemyAI>(out _))
                    OnEnemyKilled?.Invoke(health, isHeadshot);

                Rigidbody hitBody = collision.collider.attachedRigidbody;

                if (hitBody != null && !hitBody.isKinematic)
                {
                    hitBody.AddForceAtPosition(
                        impactDirection * deathImpulse,
                        contact.point,
                        ForceMode.Impulse
                    );
                }
            }
        }

        if (collision.collider.TryGetComponent(out ArcheryTarget target))
        {
            target.OnArrowHit(contact.point, firedFrom);
        }

        if (impactEffectPrefab != null)
        {
            Instantiate(
                impactEffectPrefab,
                contact.point + contact.normal * 0.01f,
                Quaternion.LookRotation(contact.normal)
            );
        }

        // Stop the arrow's physics.
        rigidBody.linearVelocity = Vector3.zero;
        rigidBody.angularVelocity = Vector3.zero;
        rigidBody.isKinematic = true;
        rigidBody.interpolation = RigidbodyInterpolation.None;
        rigidBody.detectCollisions = false;

        // Disable further collisions.
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        // Align the arrowhead with the collision point.
        transform.position += contact.point - arrowTip.position;

        // Push the arrowhead slightly into the surface.
        transform.position += transform.forward * embedDepth;

        // Follow the object if it moves.
        transform.SetParent(collision.collider.transform, true);

        PlayImpactSound();
    }

    private void PlayImpactSound()
    {
        SoundEffect sfx = impactSFX[Random.Range(0, impactSFX.Length)];
        sfx.PlaySound();
    }

    public void ResetProjectile()
    {
        Initialize();

        isEmbedded = false;

        arrowTrail.emitting = false;
        arrowTrail.Clear();

        flightNoiseTimer = 0f;

        rigidBody.linearVelocity = Vector3.zero;
        rigidBody.angularVelocity = Vector3.zero;
        rigidBody.detectCollisions = true;
        rigidBody.isKinematic = false;
        rigidBody.interpolation = RigidbodyInterpolation.Interpolate;

        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = true;
        }
    }

    public void Launch(Vector3 direction, float speed, Vector3 launchPosition)
    {
        firedFrom = launchPosition;

        arrowTrail.Clear();
        arrowTrail.emitting = true;

        rigidBody.linearVelocity = direction.normalized * speed;
    }

    public void OnReturnToPool()
    {
        arrowTrail.emitting = false;
        arrowTrail.Clear();
    }
}
