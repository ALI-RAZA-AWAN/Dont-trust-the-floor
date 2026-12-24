using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class MazeBox : MonoBehaviour
{
    [SerializeField] private Collider2D player;
    [SerializeField] private Collider2D[] shelves;
    private Rigidbody2D body;
    private BoxCollider2D box;
    private int shelf;
    private bool dropping;
    private bool passingPlayer;
    private Vector2 landing;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        if (body.bodyType == RigidbodyType2D.Static) return;

        if (dropping)
        {
            // Leave space on the outside of the bend for the player to turn around.
            if (Vector2.Distance(body.position, landing) > 0.01f)
            {
                Vector2 target = Mathf.Abs(body.position.x - landing.x) > 0.01f
                    ? new Vector2(landing.x, body.position.y)
                    : landing;
                body.MovePosition(Vector2.MoveTowards(body.position, target, 7f * Time.fixedDeltaTime));
                return;
            }
            body.bodyType = RigidbodyType2D.Dynamic;
            body.linearVelocity = Vector2.zero;
            dropping = false;
            shelf++;
        }

        bool goingLeft = shelf % 2 == 0;
        if (passingPlayer)
        {
            bool behind = goingLeft ? player.bounds.min.x > box.bounds.max.x
                                    : player.bounds.max.x < box.bounds.min.x;
            if (!behind) return;
            Physics2D.IgnoreCollision(box, player, false);
            passingPlayer = false;
        }

        if (shelf + 1 >= shelves.Length) return;
        Bounds surface = shelves[shelf].bounds;
        float edge = goingLeft ? surface.min.x : surface.max.x;
        if (goingLeft ? body.position.x > edge + 0.05f : body.position.x < edge - 0.05f) return;

        Vector3 half = box.bounds.extents;
        float dropX = edge + (goingLeft ? -1f : 1f) * (half.x + 0.06f);
        float dropY = shelves[shelf + 1].bounds.max.y + half.y + 0.02f;
        landing = new Vector2(dropX, dropY);
        Physics2D.IgnoreCollision(box, player, true);
        passingPlayer = true;
        body.linearVelocity = Vector2.zero;
        body.bodyType = RigidbodyType2D.Kinematic;
        dropping = true;
    }
}
