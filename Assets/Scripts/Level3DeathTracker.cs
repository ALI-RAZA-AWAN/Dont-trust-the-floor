using UnityEngine;

public class Level3DeathTracker : MonoBehaviour
{
    private bool counted = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !counted)
        {
            counted = true;
            SawWall.RegisterDeath();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !counted)
        {
            counted = true;
            SawWall.RegisterDeath();
        }
    }
}