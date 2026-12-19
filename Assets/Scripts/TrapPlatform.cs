using UnityEngine;

public class TrapPlatform : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(0f, -4f, 0f);
    public float moveSpeed = 8f;
    public float triggerDelay = 0.25f;

    private Vector3 targetPos;
    private bool triggered;
    private bool shouldMove;

    private void Start()
    {
        targetPos = transform.position + moveOffset;
    }

    private void Update()
    {
        if (shouldMove)
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!triggered && collision.gameObject.CompareTag("Player"))
        {
            triggered = true;
            Invoke(nameof(StartMove), triggerDelay);
        }
    }

    private void StartMove()
    {
        shouldMove = true;
    }
}