using UnityEngine;
using Cinemachine;

public class KillBox : MonoBehaviour
{
    public string targetTag = "Player";
    public Cinemachine

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;
        if (!other.CompareTag(targetTag)) return;

        Kill(other.gameObject);
    }

    private void Kill(GameObject obj)
    {
        if (obj == null) return;

    }
}
