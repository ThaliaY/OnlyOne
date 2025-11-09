using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;

public class KillBox : MonoBehaviour
{
    public CinemachineImpulseSource impulseSource;
    public Camera camerax;
    public GameObject player;

    private void Update()
    {
        Vector3 screenPos = camerax.WorldToScreenPoint(player.transform.position);
        if(screenPos.x < 0f) {
            Kill(player);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("KillBox triggered by " + collision.gameObject.name);
        Kill(collision.gameObject);
    }

    private void Kill(GameObject obj)
    {
        if (obj == null) return;
        StartCoroutine(DoKillAndChange(obj));
    }

    private System.Collections.IEnumerator DoKillAndChange(GameObject obj)
    {
        if (obj == null) yield break;

        // play impulse if available
        if (impulseSource != null)
        {
            impulseSource.GenerateImpulseWithVelocity(new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0));
        }

        // do other crazy shit

        // wait half a second before changing scene
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene("Game Over");
    }
}
