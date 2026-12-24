using UnityEngine;

public class SimpleSpikeTrap : MonoBehaviour
{
    public float moveToX = -2.2f;
    public float moveSpeed = 40f;
    public bool instant = true;

    private bool triggered;
    private Vector3 targetPos;

    private void Awake()
    {
        targetPos = new Vector3(moveToX, transform.position.y, transform.position.z);
    }

    public void TriggerTrap()
    {
        if (triggered) return;
        triggered = true;

        if (instant)
            transform.position = targetPos;
    }

    private void Update()
    {
        if (!triggered || instant) return;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }
}