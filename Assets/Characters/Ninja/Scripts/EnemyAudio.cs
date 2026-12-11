using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyAudio : CharacterAudio
{
    [SerializeField] private AudioSource footAudioSource;
    [SerializeField] private AudioSource voiceAudioSource;

    [Header("Movement")]
    [SerializeField] private SoundEffect[] footsteps;

    [Header("Combat")]
    [SerializeField] private SoundEffect[] damageSounds;
    [SerializeField] private SoundEffect[] deathSounds;
    [SerializeField] private SoundEffect[] impactSounds;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();

        InitializeSounds(footsteps, footAudioSource);
        InitializeSounds(damageSounds, voiceAudioSource);
        InitializeSounds(deathSounds, voiceAudioSource);

        InitializeSounds(impactSounds, footAudioSource);
    }

    private void OnEnable()
    {
        health.OnDamageTaken += HandleDamageTaken;
        health.OnDeath += PlayDeath;
    }

    private void OnDisable()
    {
        health.OnDamageTaken -= HandleDamageTaken;
        health.OnDeath -= PlayDeath;
    }

    public void PlayFootstep()
    {
        if (!health.IsDead)
            PlayRandomSound(footsteps);
    }

    private void HandleDamageTaken(Vector3 direction)
    {
        PlayRandomSound(impactSounds);
        PlayRandomSound(damageSounds);
    }

    private void PlayDeath()
    {
        PlayRandomSound(impactSounds);
        PlayRandomSound(deathSounds);
    }
}