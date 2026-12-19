using UnityEngine;

public class OrbCollect : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            gameObject.SetActive(false);
    }
}