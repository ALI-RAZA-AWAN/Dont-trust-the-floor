using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip deathSfx;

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
    }

    public void PlayDeathSfx()
    {
        if (sfxSource != null && deathSfx != null)
            sfxSource.PlayOneShot(deathSfx);
    }
}
