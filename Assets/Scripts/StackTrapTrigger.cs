using UnityEngine;

public class StackTrapTrigger : MonoBehaviour
{
    public StackTrapManager manager;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && manager != null)
            manager.StartTrap();
    }
}