using UnityEngine;

// Put this on MachineFrame. Use a separate source so stopping the
// rolling loop never cuts off an impact or the win cue.
[RequireComponent(typeof(AudioSource))]
[DisallowMultipleComponent]
public sealed class SlotAudio : MonoBehaviour
{
    [SerializeField] private AudioClip lever;
    [SerializeField] private AudioClip rolling;
    [SerializeField] private AudioClip reelStop;
    [SerializeField] private AudioClip win;

    private AudioSource effects;
    private AudioSource motor;
    private int stops;

    private void Awake()
    {
        effects = GetComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0f;
        motor = gameObject.AddComponent<AudioSource>();
        motor.playOnAwake = false;
        motor.spatialBlend = 0f;
        motor.loop = true;
        motor.volume = 0.5f;
        motor.outputAudioMixerGroup = effects.outputAudioMixerGroup;
    }

    public void PlayLever()
    {
        CancelInvoke(nameof(PlayChime));
        stops = 0;
        if (lever) effects.PlayOneShot(lever, 0.8f);
        motor.Stop();
        motor.clip = rolling;
        motor.volume = 0.5f;
        if (rolling) motor.Play();
    }

    // One call per completed reel on this three-reel machine.
    public void PlayStop()
    {
        stops++;
        if (stops >= 3) motor.Stop();
        else motor.volume = stops == 1 ? 0.36f : 0.23f;
        if (reelStop) effects.PlayOneShot(reelStop, 0.78f);
    }

    public void PlayWin()
    {
        motor.Stop();
        Invoke(nameof(PlayChime), 0.17f);
    }

    private void PlayChime()
    {
        if (win) effects.PlayOneShot(win, 0.66f);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(PlayChime));
        if (motor) motor.Stop();
    }
}
