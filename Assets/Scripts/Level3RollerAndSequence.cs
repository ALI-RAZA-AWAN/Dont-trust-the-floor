using UnityEngine;

public class Level3RollerAndSequence : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform roller;
    public Transform exitDoor;
    public Collider2D exitDoorCollider;
    public SpriteRenderer doorRenderer;

    [Header("Roller Line & Speeds")]
    public float lineEndX = 4.2f;
    public float rollerOffsetFromPlayer = 2.2f;
    public float returnBackOffset = 3.2f;
    public float followSpeed = 7f;
    public float returnSpeed = 5f;
    public float chargeSpeed = 9f;
    public float spinSpeed = 540f;
    public Rigidbody2D secondPlatformRb;
    public float fallGravityScale = 3.5f;

    [Header("Roller Scales")]
    public Vector3 normalScale = Vector3.one;
    public Vector3 smallScale = new Vector3(0.25f, 0.25f, 1f);
    public Vector3 bigScale = new Vector3(1.45f, 1.45f, 1f);
    public float scaleSpeed = 5f;

    [Header("Door Swap & Roller")]
    public Vector3 doorPosA = new Vector3(8.0f, -0.5f, 0f);
    public Vector3 doorPosB = new Vector3(-9.39f, -0.5f, 0f);
    public Vector3 doorRollerOffset = new Vector3(0f, 0.2f, 0f);
    public float doorRollerDuration = 1.0f;

    [Header("Door Colors (Optional)")]
    public Color lockedColor = Color.gray;
    public Color openColor = Color.green;

    // 0: follow player
    // 1: return back + shrink
    // 2: wait player crosses/jumps over small roller
    // 3: grow + charge to lineEndX
    // 4: waiting for one-shot triggers
    private int phase = 0;

    private bool swapToBDone = false;
    private bool swapBackDone = false;
    private bool doorRollerDone = false;

    private bool doorRollerActive = false;
    private float doorRollerTimer = 0f;
    private float playerPrevY = 0f;

    private void Start()
    {
        if (exitDoor != null)
            exitDoor.position = doorPosA;

        SetDoorOpen(false);

        if (roller != null)
        {
            roller.localScale = normalScale;
            roller.gameObject.SetActive(true);
        }

        if (player != null)
            playerPrevY = player.position.y;

            if (secondPlatformRb != null)
        {
            secondPlatformRb.bodyType = RigidbodyType2D.Kinematic;
            secondPlatformRb.gravityScale = 0f;
        }
    }

    private void Update()
    {
        if (player != null && roller != null)
            HandleRollerPhase();

        if (doorRollerActive)
            HandleDoorRollerTimer();
    }

    private void HandleRollerPhase()
    {
        bool jumped = (player.position.y - playerPrevY) > 0.08f || Input.GetKeyDown(KeyCode.Space);
        playerPrevY = player.position.y;

        switch (phase)
        {
            case 0: // Player ke saath aage
                float followX = Mathf.Min(player.position.x + rollerOffsetFromPlayer, lineEndX);
                MoveRollerX(followX, followSpeed);
                SpinRoller(-1f);

                if (player.position.x >= lineEndX - 0.8f)
                    phase = 1;
                break;

            case 1: // Peeche (left) aaye + chhota ho
                float backX = player.position.x - returnBackOffset;
                MoveRollerX(backX, returnSpeed);
                roller.localScale = Vector3.MoveTowards(roller.localScale, smallScale, scaleSpeed * Time.deltaTime);
                SpinRoller(1f);

                if (Mathf.Abs(roller.position.x - backX) < 0.45f &&
                    roller.localScale.x <= smallScale.x + 0.05f)
                {
                    phase = 2;
                }
                break;

            case 2: // Upar se guzre/jump kare
                roller.localScale = Vector3.MoveTowards(roller.localScale, smallScale, scaleSpeed * Time.deltaTime);
                SpinRoller(1f);

                if (player.position.x > roller.position.x + 0.35f ||
                    (jumped && player.position.x >= roller.position.x - 0.7f))
                {
                    phase = 3;
                }
                break;

            case 3: // Bara ho kar line end tak
                roller.localScale = Vector3.MoveTowards(roller.localScale, bigScale, scaleSpeed * Time.deltaTime);
                MoveRollerX(lineEndX, chargeSpeed);
                SpinRoller(-1f);

                if (Mathf.Abs(roller.position.x - lineEndX) < 0.15f)
                {
                    roller.gameObject.SetActive(false);
                    phase = 4;
                }
                break;
        }
    }

    private void HandleDoorRollerTimer()
    {
        doorRollerTimer -= Time.deltaTime;
        if (roller != null)
            roller.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);

        if (doorRollerTimer <= 0f)
        {
            doorRollerActive = false;
            if (roller != null) roller.gameObject.SetActive(false);
            SetDoorOpen(true);
        }
    }

    // One-shot 1: 2nd line jump par Door A -> B
    public bool TriggerSwapToB()
    {
        if (swapToBDone) return false;
        swapToBDone = true;

        if (exitDoor != null) exitDoor.position = doorPosB;
        if (secondPlatformRb != null)
        {
            secondPlatformRb.bodyType = RigidbodyType2D.Dynamic;
            secondPlatformRb.gravityScale = fallGravityScale;
        }
        SetDoorOpen(false);
        return true;
    }

    // One-shot 2: Wapis aate waqt Door B -> A
    public bool TriggerSwapBackToA()
    {
        if (!swapToBDone || swapBackDone) return false;
        swapBackDone = true;

        if (exitDoor != null) exitDoor.position = doorPosA;
        SetDoorOpen(false);
        return true;
    }

    // One-shot 3: Dobara door ke paas aane par roller + timer + open
    public bool TriggerDoorRoller()
    {
        if (!swapBackDone || doorRollerDone) return false;
        doorRollerDone = true;

        if (roller != null && exitDoor != null)
        {
            roller.localScale = normalScale;
            roller.position = exitDoor.position + doorRollerOffset;
            roller.gameObject.SetActive(true);
        }

        doorRollerTimer = doorRollerDuration;
        doorRollerActive = true;
        return true;
    }

    private void MoveRollerX(float targetX, float speed)
    {
        Vector3 p = roller.position;
        p.x = Mathf.MoveTowards(p.x, targetX, speed * Time.deltaTime);
        roller.position = p;
    }

    private void SpinRoller(float dir)
    {
        roller.Rotate(0f, 0f, dir * spinSpeed * Time.deltaTime);
    }

    private void SetDoorOpen(bool open)
    {
        if (exitDoorCollider != null)
            exitDoorCollider.enabled = open;
        if (doorRenderer != null)
            doorRenderer.color = open ? openColor : lockedColor;
    }
}