using Unity.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public int rounds = 5;

    private void FixedUpdate()
    {
        transform.position += new Vector3(rounds, 0, 0) * Time.fixedDeltaTime;
    }
}
