using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public int rounds = 5;
    public GameObject player;
    private bool boundsPast = false;

    private void Start()
    {
        Globals.OnReset += HandleReset;
    }
    private void OnDestroy()
    {
        Globals.OnReset -= HandleReset;
    }
    private void HandleReset()
    {
        transform.position = new Vector3(-44.4f, -1886, 0);
        boundsPast = false;
        Globals.ResetTaskCompleted();
    }
    private void FixedUpdate()
    {
        rounds = Globals.loopsCompleted;
        if (player != null && player.transform.position.x > -45 && !boundsPast)
        {
            boundsPast = true;
        }
        if (boundsPast)
        {
            transform.position += new Vector3(2*rounds, 0, 0) * Time.fixedDeltaTime;
        }
    }
}
