using Unity.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public int rounds = 5;
    public GameObject player;
    private bool boundsPast = false;

    private void FixedUpdate()
    {
        if (player != null && player.transform.position.x > -45 && !boundsPast)
        {
            boundsPast = true;
        }
        if (boundsPast)
        {
            transform.position += new Vector3(rounds, 0, 0) * Time.fixedDeltaTime;
        }
    }
}
