using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [Header("Death Settings")]
    [SerializeField, Min(0f)] private float restartDelay = 0.05f;

    [Header("Blast Effect")]
    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private SpriteRenderer blastRenderer;
    [SerializeField] private Sprite[] blastFrames;
    [SerializeField, Min(1f)] private float blastFps = 24f;

    private bool isDead;

    private void Awake()
    {
        if (playerRenderer == null)
            playerRenderer = GetComponent<SpriteRenderer>();

        if (blastRenderer != null)
            blastRenderer.gameObject.SetActive(false);
    }

    public void Kill()
    {
        if (isDead) return;
        isDead = true;

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null)
            movement.LockMovement();

        if (playerRenderer != null)
            playerRenderer.enabled = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDeathSfx();

        StartCoroutine(PlayBlastAndRestart());
    }

    private IEnumerator PlayBlastAndRestart()
    {
        if (blastRenderer != null && blastFrames != null && blastFrames.Length > 0)
        {
            blastRenderer.gameObject.SetActive(true);
            float frameDuration = 1f / blastFps;

            for (int i = 0; i < blastFrames.Length; i++)
            {
                if (blastFrames[i] == null) continue;
                blastRenderer.sprite = blastFrames[i];
                yield return new WaitForSeconds(frameDuration);
            }
        }

        if (restartDelay > 0f)
            yield return new WaitForSeconds(restartDelay);

        if (GameManager.Instance != null)
            GameManager.Instance.RestartLevel();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsDeadly(collision.collider)) Kill();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsDeadly(other)) Kill();
    }

    private static bool IsDeadly(Collider2D other)
    {
        return other.CompareTag("Hazard") || other.CompareTag("KillZone");
    }
}