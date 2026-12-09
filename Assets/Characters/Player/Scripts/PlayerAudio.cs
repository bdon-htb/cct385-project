using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    [Header("Archery")]
    [SerializeField] private SoundEffect bowDraw;
    [SerializeField] private SoundEffect bowRelease;
    [SerializeField] private SoundEffect kyudoRelease;

    [Header("Movement")]
    [SerializeField] private SoundEffect[] footsteps;
    [SerializeField] private SoundEffect jumpLand;

    private void Awake()
    {
        bowDraw.Initialize(audioSource);
        bowRelease.Initialize(audioSource);
        jumpLand.Initialize(audioSource);
        kyudoRelease.Initialize(audioSource);

        foreach (SoundEffect sfx in footsteps)
        {
            sfx.Initialize(audioSource);
        }
    }

    public void PlayBowDraw()
    {
        bowDraw.PlaySound();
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
        SoundEffect sfx = footsteps[Random.Range(0, footsteps.Length)];
        sfx.PlaySound();
    }

    public void PlayLanding()
    {
        jumpLand.PlaySound();
    }
}
