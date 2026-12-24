using UnityEngine;

public class SawWallTrigger : MonoBehaviour
{
    public SawWall sawWall;
    public bool isDoorTrapTrigger = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || sawWall == null) return;

        if (isDoorTrapTrigger)
            sawWall.TriggerDoorTrap();
        else
            sawWall.StartMoving();
    }
}