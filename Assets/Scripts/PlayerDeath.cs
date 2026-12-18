using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField, Min(0f)] private float restartDelay = 0.2f;
    private bool isDead;

    public void Kill()
    {
        if (isDead) return;
        isDead = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDeathSfx();
        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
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
