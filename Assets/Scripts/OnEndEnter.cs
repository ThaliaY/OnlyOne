using UnityEngine;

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
        Globals.TriggerReset(4);
        Debug.Log("Loops Completed: " + Globals.loopsCompleted);
    } 
}
