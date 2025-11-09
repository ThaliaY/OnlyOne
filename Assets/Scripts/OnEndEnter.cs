using UnityEngine;
using UnityEngine.SceneManagement;

public class OnEndEnter : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("End Triggered by " + collision.gameObject.name);
            onReachEnd();
        }
    }

    void onReachEnd()
    {
        Globals.loopsCompleted++;
        // 4 tasks: Movement, ColorChange, KillBox, and PlayerReplayPlayer
        SceneManager.LoadScene("Win");
        //Globals.TriggerReset(4);
        
    } 
}
