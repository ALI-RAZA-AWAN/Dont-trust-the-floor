using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource walkSource;
    [SerializeField] private AudioClip deathSfx;
    [SerializeField] private AudioClip jumpSfx;
    [SerializeField] private AudioClip walkSfx;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource != null) musicSource.loop = true;
        if (walkSource != null)
        {
            walkSource.clip = walkSfx;
            walkSource.loop = true;
            walkSource.playOnAwake = false;
        }
    }

    public void PlayDeathSfx()
    {
        SetWalking(false);
        if (sfxSource != null && deathSfx != null)
            sfxSource.PlayOneShot(deathSfx);
    }

    public void PlayJumpSfx()
    {
        if (sfxSource != null && jumpSfx != null)
            sfxSource.PlayOneShot(jumpSfx);
    }

    public void SetWalking(bool isWalking)
    {
        if (walkSource == null || walkSfx == null) return;

        if (isWalking && !walkSource.isPlaying)
            walkSource.Play();
        else if (!isWalking && walkSource.isPlaying)
            walkSource.Stop();
    }
}