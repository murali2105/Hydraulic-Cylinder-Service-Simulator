using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource source;

    public AudioClip switchSound;
    public AudioClip boltSound;
    public AudioClip rodSound;
    public AudioClip glandSound;
    public AudioClip oilDrainSound;
    public AudioClip oilFillSound;
    public AudioClip hoseSound;
    public AudioClip machineSound;
    public AudioClip successSound;

    void Awake()
    {
        Instance = this;
    }

    public void Play(AudioClip clip)
    {
        source.PlayOneShot(clip);
    }
}