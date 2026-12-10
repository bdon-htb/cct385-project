using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerAudio : CharacterAudio
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource footAudioSource;
    [SerializeField] private AudioSource voiceAudioSource;
    [SerializeField] private AudioSource bowAudioSource;

    [Header("Archery")]
    [SerializeField] private SoundEffect bowDraw;
    [SerializeField] private SoundEffect bowRelease;
    [SerializeField] private SoundEffect kyudoRelease;

    [Header("Movement")]
    [SerializeField] private SoundEffect[] footsteps;
    [SerializeField] private SoundEffect jumpLand;

    [Header("Combat")]
    [SerializeField] private SoundEffect[] damageSounds;
    [SerializeField] private SoundEffect[] deathSounds;
    [SerializeField] private SoundEffect[] impactSounds;


    private Health health;
    private AudioSource drawAudioSource;

    private void Awake()
    {
        health = GetComponent<Health>();

        jumpLand.Initialize(footAudioSource);
        InitializeSounds(footsteps, footAudioSource);

        InitializeSounds(damageSounds, voiceAudioSource);
        InitializeSounds(deathSounds, voiceAudioSource);

        drawAudioSource = gameObject.AddComponent<AudioSource>();
        drawAudioSource.outputAudioMixerGroup = bowAudioSource.outputAudioMixerGroup;
        drawAudioSource.spatialBlend = bowAudioSource.spatialBlend;
        drawAudioSource.volume = bowAudioSource.volume;
        drawAudioSource.playOnAwake = false;
        bowDraw.Initialize(drawAudioSource);
        bowRelease.Initialize(bowAudioSource);
        kyudoRelease.Initialize(bowAudioSource);

        InitializeSounds(impactSounds, bowAudioSource);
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

    public void PlayBowDraw()
    {
        bowDraw.PlaySound();
    }

    public void StopBowDraw()
    {
        if (drawAudioSource != null) drawAudioSource.Stop();
    }

    public void PlayBowRelease(bool headshot = false)
    {
        if (headshot)
            kyudoRelease.PlaySound();
        else
            bowRelease.PlaySound();
    }

    public void PlayFootstep()
    {
        PlayRandomSound(footsteps);
    }

    public void PlayLanding()
    {
        jumpLand.PlaySound();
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
