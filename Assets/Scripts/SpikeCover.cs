using UnityEngine;

public class SpikeCover : MonoBehaviour
{
    public GameObject spikesToHide;
    public float coverWidth = 2.3f;   // Gap ke mutabiq width
    public float coverHeight = 1.0f;  // Floor ke level jitni height

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("PushBox")) return;

        Rigidbody2D boxRb = collision.GetComponent<Rigidbody2D>();
        if (boxRb != null)
        {
            boxRb.linearVelocity = Vector2.zero;
            boxRb.bodyType = RigidbodyType2D.Static;
        }

        // Exact spikes ki position par snap
        collision.transform.position = transform.position;
        collision.transform.rotation = Quaternion.identity;

        // Exact width aur height set karein taake gap bilkul band ho jaye
        collision.transform.localScale = new Vector3(coverWidth, coverHeight, 1f);

        if (spikesToHide != null)
            spikesToHide.SetActive(false);

        gameObject.SetActive(false);
    }
}