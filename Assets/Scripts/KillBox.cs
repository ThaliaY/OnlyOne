using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;

public class KillBox : MonoBehaviour
{
    public CinemachineImpulseSource impulseSource;
    public Camera camerax;
    public CinemachineSplineDolly dolly;
    public GameObject player;
    
    private bool isCameraResetting = false;

    private void Awake()
    {
        Globals.OnReset += HandleReset;
    }

    private void OnDestroy()
    {
        Globals.OnReset -= HandleReset; // Cleanup
    }
    
    private void HandleReset()
    {
        StartCoroutine(ResetCamera());
    }
    private void Update()
    {
        // Skip off-screen kill check while camera is resetting
        if (isCameraResetting)
            return;
            
        Vector3 screenPos = camerax.WorldToScreenPoint(player.transform.position);
        if (screenPos.x < 0f)
        {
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

    private System.Collections.IEnumerator ResetCamera()
    {
        // Disable off-screen kill check while camera resets
        isCameraResetting = true;
        dolly.Damping.Enabled = false;

        yield return new WaitForSeconds(Globals.wait); // Adjust duration as needed
        
        // Re-enable off-screen kill check
        dolly.Damping.Enabled = true;
        isCameraResetting = false;
        
        // Signal that this reset task is complete
        Globals.ResetTaskCompleted();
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

        Globals.loopsCompleted = 1;
        Globals.reset = false;
        Globals.playerScore = 0;

        SceneManager.LoadScene("Game Over");
    }
}
