using UnityEngine;

public abstract class CharacterAudio : MonoBehaviour
{
    protected void InitializeSounds(
        SoundEffect[] sounds,
        AudioSource source)
    {
        if (sounds == null)
            return;

        foreach (SoundEffect sfx in sounds)
            sfx.Initialize(source);
    }

    protected void PlayRandomSound(SoundEffect[] sounds)
    {
        if (sounds == null || sounds.Length == 0)
            return;

        sounds[Random.Range(0, sounds.Length)].PlaySound();
    }
}